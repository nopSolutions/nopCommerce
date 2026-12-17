# Antares Tienda (nopCommerce) — Despliegue en QA

Guía para desplegar la tienda en el host de QA (`tienda-qa.antaresautomation.com`) a partir de una imagen publicada con `dev/release.ps1` / `dev/release.sh`. Está pensada para que la siga un operador o un agente autónomo: **leer completa antes de ejecutar.**

## Stack

- **App**: nopCommerce 5.00 (ASP.NET Core / .NET 10) — contenedor `nopcommerce`, imagen `registry.antaresautomation.com/antares-tienda:<tag>` construida desde `docker/Dockerfile`.
- **DB**: MySQL, **externa** al compose. Corre en otro contenedor del host, accesible por la red `database-antares-net`.
- **Proxy / TLS**: Traefik, red `reverse-proxy-net`, certificado Let's Encrypt (`certresolver=letsencrypt`). El contenedor no expone puertos al host.
- **Orquestación**: Docker Compose v2 con `docker/docker-compose.qa.yml`.

### Volúmenes

| Volumen | Montaje | Contenido |
|---|---|---|
| `nop_appdata` | `/app/App_Data` | `appsettings.json` (cadena de conexión a la DB), `plugins.json`, DataProtectionKeys. **Crítico**: sin él la tienda vuelve al asistente de instalación. |
| `nop_images` | `/app/wwwroot/images` | Imágenes de productos y miniaturas. |
| `nop_plugins` | `/app/Plugins` | Plugins. Se reemplaza al arrancar con los de la imagen (ver nota). |

Para backups: dump de la base MySQL + los volúmenes `nop_appdata` y `nop_images` (`nop_plugins` se regenera solo).

> **`nop_plugins` se sincroniza con la imagen**: en cada arranque, `docker/entrypoint.sh` borra el contenido de `/app/Plugins` y copia los plugins que trae la imagen (`/app/Plugins.image`). Así una release nunca corre con plugins viejos compilados para otra versión del código (antes eso tiraba la tienda con `MissingMethodException`). Consecuencia: un plugin subido desde el admin se pierde al reiniciar; los plugins se agregan al repo. Qué plugins están *instalados* sigue guardado en `App_Data/plugins.json` y en la base.

### Base de datos e instalación

nopCommerce no tiene migraciones manuales: al arrancar, aplica las migraciones pendientes sobre la base ya instalada. La **primera vez** (con `nop_appdata` vacío) redirige todo a `/install`, donde se cargan los datos de la DB MySQL y del administrador. Después, el resultado queda guardado en `App_Data/appsettings.json`, dentro del volumen.

## Prerrequisitos del host

- Docker Engine ≥ 24 y Docker Compose v2 (`docker compose`, no `docker-compose`).
- Redes externas creadas: `database-antares-net` y `reverse-proxy-net` (`docker network ls`).
- Traefik corriendo y el DNS de `tienda-qa.antaresautomation.com` apuntando al host.
- MySQL accesible en `database-antares-net`, con una base y un usuario para la tienda.
- Credenciales de `registry.antaresautomation.com`.

## Paso 1 — Publicar la imagen (desde la máquina de desarrollo)

```powershell
dev release            # o: .\dev\release.ps1   /   bash dev/release.sh
```

El script pregunta el nombre de la imagen (por defecto `antares-tienda`) y el tag. Si no se escribe un tag, usa el tag git del último commit; si el commit no tiene tag, usa `git describe --tags`. Publica la imagen con ese tag y también como `latest`, y guarda una copia en `release/<imagen>-<tag>.tar`.

## Paso 2 — Desplegar en QA

```bash
cd /ruta/al/repo/nopCommerce
docker login registry.antaresautomation.com

export TIENDA_VERSION=<tag>        # o latest
docker compose -f docker/docker-compose.qa.yml pull
docker compose -f docker/docker-compose.qa.yml up -d
```

Si la versión trae migraciones nuevas (por ejemplo, el link de LinkedIn), nopCommerce las aplica al arrancar, pero la configuración que ya tenía en caché no se refresca. Después del primer arranque, reiniciar una vez el contenedor (`docker restart nopcommerce`) o usar *Admin → Sistema → Mantenimiento → Limpiar caché*.

Si el despliegue es **desde cero** (volúmenes vacíos), entrar a `https://tienda-qa.antaresautomation.com/install` y completar:

- Base de datos: **MySQL**, servidor = nombre del contenedor MySQL en `database-antares-net`, base / usuario / password de la tienda.
- No marcar *Create database* si la base ya existe.
- Email y password del administrador.

### Migrar desde la imagen oficial (`nopcommerceteam/nopcommerce`)

Los volúmenes creados por la imagen oficial tienen otro dueño. Nuestra imagen corre como el usuario `app` (uid 1654), así que sin este paso la app se cae con `Access to the path '/app/App_Data/plugins.json' is denied`. Además, `nop_plugins` contiene plugins compilados para la versión vieja. Hacerlo **una sola vez**:

```bash
docker stop nopcommerce
docker volume ls | grep nop_            # anotar el prefijo real de los volúmenes (<stack>_nop_...)
P=<stack>                               # ej. nopcommerce-qa

# 1. Backup (DB + volúmenes). Las migraciones 4.80 → 5.x corren en el próximo arranque.
docker exec <contenedor-mysql> sh -c 'mysqldump -uroot -p"$MYSQL_ROOT_PASSWORD" --single-transaction <base>' > tienda-pre-upgrade.sql
for v in nop_appdata nop_images nop_plugins; do
  docker run --rm -v ${P}_$v:/data -v "$PWD":/backup alpine tar czf /backup/$v-pre-upgrade.tgz -C /data .
done

# 2. Plugins: descartar los de la versión vieja (se repoblarán desde la imagen)
docker rm nopcommerce
docker volume rm ${P}_nop_plugins

# 3. Permisos para el usuario app (1654)
docker run --rm -v ${P}_nop_appdata:/a -v ${P}_nop_images:/b alpine chown -R 1654:1654 /a /b

# 4. Levantar y seguir el log (la primera vez aplica las migraciones; puede tardar minutos)
docker compose -f docker/docker-compose.qa.yml up -d
docker logs -f nopcommerce
```

Cuando arranque, reiniciar una vez (`docker restart nopcommerce`) para refrescar la caché de configuración.

## Paso 3 — Verificación

```bash
docker compose -f docker/docker-compose.qa.yml ps
docker compose -f docker/docker-compose.qa.yml logs --tail=100 nopcommerce
curl -fsSI https://tienda-qa.antaresautomation.com/
```

Criterios de éxito:

1. El contenedor `nopcommerce` está `running` y no se reinicia.
2. `GET /` responde 200 (o 302 a `/install` solo en un despliegue desde cero).
3. Login en `/admin` funciona.
4. `docker inspect nopcommerce --format '{{.Config.Image}}'` muestra el tag esperado.

## Troubleshooting

| Síntoma | Causa probable | Acción |
|---|---|---|
| `pull access denied` / `unauthorized` | Falta login al registry | `docker login registry.antaresautomation.com`. |
| `network database-antares-net declared as external, but could not be found` | Redes externas no creadas | Crear la red o levantar primero el stack de DB / Traefik. |
| Redirige a `/install` tras una actualización | `nop_appdata` borrado o no montado | Restaurar el volumen desde un backup. **No** reinstalar sobre la base con datos. |
| Error de conexión a la DB en logs | MySQL caído o fuera de `database-antares-net` | `docker network inspect database-antares-net`; revisar la cadena en `App_Data/appsettings.json`. |
| 404 / certificado inválido | Traefik no tomó las labels | `docker logs traefik`; verificar que el contenedor está en `reverse-proxy-net`. |
| `MissingMethodException` en un plugin / cambios de un plugin no aparecen | El contenedor no refrescó `nop_plugins` (imagen anterior a `docker/entrypoint.sh`, o el volumen no es del uid 1654) | Buscar `nop-entrypoint:` en los logs. Si dice `WARNING`: `docker run --rm -v nopcommerce-qa_nop_plugins:/p alpine chown -R 1654:1654 /p` y reiniciar. |

## Operaciones comunes

```bash
COMPOSE="docker compose -f docker/docker-compose.qa.yml"

# Logs en vivo
$COMPOSE logs -f nopcommerce

# Rollback a una versión anterior
TIENDA_VERSION=<tag-anterior> $COMPOSE up -d

# Shell dentro del contenedor
$COMPOSE exec nopcommerce sh

# Backup de volúmenes
mkdir -p backups
for v in nop_appdata nop_images; do
  docker run --rm -v nopcommerce-qa_$v:/data -v "$PWD/backups":/backup alpine \
    tar czf /backup/$v-$(date +%F-%H%M).tgz -C /data .
done
```

Los plugins no necesitan ningún paso: cada arranque los copia desde la imagen.

## Reglas para el agente

1. **Nunca** commitear `.env`, `release/` ni dumps de `backups/` (están en `.gitignore`).
2. **Nunca** borrar `nop_appdata` ni la base de datos sin un backup confirmado y sin autorización del operador.
3. **Nunca** reinstalar desde `/install` sobre una base con datos reales.
4. **Nunca** usar `--no-verify` ni saltear hooks.
5. Si una operación falla en mitad del flujo, **no** seguir adelante «para ver qué pasa»: detenerse, capturar logs (`docker compose -f docker/docker-compose.qa.yml logs --tail=200 nopcommerce`) y reportar.
6. Desplegar siempre un tag concreto, no `latest`: así se sabe qué versión corre y se puede volver atrás.
