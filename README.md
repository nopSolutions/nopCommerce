<p align="center">
  <img width="160" src="assets/logo-animated.svg" alt="Antares">
</p>

<h1 align="center">Antares Tienda</h1>

<p align="center">
  <b>Tienda online de Antares Automation, construida sobre nopCommerce.</b><br>
  Catálogo, pedidos y clientes, con la identidad visual de Antares y un checkout adaptado a cómo vendemos hoy.<br>
  Desarrollado por <b>Antares Automation</b>.
</p>

<p align="center">
  <img alt="nopCommerce" src="https://img.shields.io/badge/nopCommerce-5.10-7ad21c?style=for-the-badge">
  <img alt=".NET" src="https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white">
  <img alt="ASP.NET Core" src="https://img.shields.io/badge/ASP.NET%20Core-MVC-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white">
  <img alt="MySQL" src="https://img.shields.io/badge/MySQL-8.0-4479A1?style=for-the-badge&logo=mysql&logoColor=white">
  <img alt="Docker" src="https://img.shields.io/badge/Docker-listo-2496ED?style=for-the-badge&logo=docker&logoColor=white">
  <img alt="Google" src="https://img.shields.io/badge/Login-Google-4285F4?style=for-the-badge&logo=google&logoColor=white">
</p>

<p align="center">
  <a href="#-qué-tiene-de-antares">Qué tiene de Antares</a> •
  <a href="#-tecnologías">Tecnologías</a> •
  <a href="#-desarrollo-local">Desarrollo</a> •
  <a href="#-release-y-despliegue">Despliegue</a> •
  <a href="#-migraciones-antares">Migraciones</a> •
  <a href="#-temas">Temas</a> •
  <a href="#-contenido-editable">Contenido</a> •
  <a href="#-licencia">Licencia</a>
</p>

---

## ✨ Qué tiene de Antares

Este repositorio es un fork de [nopCommerce](https://github.com/nopSolutions/nopCommerce) con las personalizaciones de la tienda de Antares.

| | |
|---|---|
| 🎨 **4 temas de marca** | `AntaresClasico`, `AntaresNoche`, `AntaresIndustrial` y `AntaresDigital`, según el *Antares Brand book 2025*. |
| 🛒 **Checkout simplificado** | Mientras la tienda no cobra ni envía, el pedido se confirma sin los pasos de facturación, envío y pago. Cada paso se puede volver a activar en *Configuración → Pedidos*. |
| 🔑 **Login con Google** | Ingreso con la cuenta de Google desde la página de login. |
| 🔗 **Redes sociales** | Enlace a LinkedIn en el pie de página. |
| 🌐 **Español** | Textos traducidos, etiquetas HTML reparadas en el paquete de idioma y topics en español. |
| ⏳ **Identidad en los detalles** | Favicon de Antares y logo animado en todos los indicadores de carga. |

---

## 🧰 Tecnologías

| Capa | Stack |
|---|---|
| Plataforma | nopCommerce 5.10 (ASP.NET Core MVC, Razor) |
| Runtime | .NET 10 |
| Base de datos | MySQL 8.0 |
| Infraestructura | Docker, Traefik, Portainer, registry `registry.antaresautomation.com` |

### 📁 Estructura del repositorio

```
ANTARES-nopCommerce/
├── assets/                  # Logos de Antares (estático, animado y de carga)
├── dev/                     # Scripts de arranque y release + DEPLOY.md
├── docker/                  # Dockerfile, entrypoint y docker-compose (dev / qa)
├── docs/                    # Documentación interna
├── src/
│   ├── Libraries/           # Núcleo de nopCommerce (Core, Data, Services)
│   ├── Plugins/             # Plugins (incluye ExternalAuth.Google)
│   └── Presentation/
│       ├── Nop.Web/                         # Tienda y admin
│       │   ├── Themes/Antares*/             # Temas de Antares
│       │   └── wwwroot/icons/antares/       # Favicon y app icons
│       └── Nop.Web.Framework/
│           └── Migrations/Antares/          # Migraciones propias
├── dev.cmd                  # Atajo: dev start | dev release
└── Antares Brand book 2025.pdf
```

---

## 💻 Desarrollo local

Levanta la tienda compilada desde el repo y un MySQL 8.0, todo en Docker:

```powershell
dev start                 # o: .\dev\dev-start.ps1   /   bash dev/dev-start.sh
```

| Servicio | URL |
|---|---|
| Tienda | `http://localhost:8080` |
| Admin | `http://localhost:8080/admin` |
| MySQL | `127.0.0.1:3306` (solo local) |

Las variables opcionales (`APP_PORT`, `DB_PORT`, `DB_ROOT_PASSWORD`, `DB_NAME`, `DB_USER`, `DB_PASSWORD`) van en un `.env` en la raíz del repo.

La primera vez, nopCommerce redirige a `/install`: elegí **MySQL** y usá el servidor `db` con los datos del `.env`.

---

## 🚢 Release y despliegue

### 1. Publicar la imagen

```powershell
dev release               # o: .\dev\release.ps1   /   bash dev/release.sh
```

El script construye `registry.antaresautomation.com/antares-tienda`, la publica con el tag de git del último commit y como `latest`, y guarda una copia en `release/`.

### 2. Desplegar en QA

QA (`tienda-qa.antaresautomation.com`) corre como **stack de Portainer** con `docker/docker-compose.qa.yml`. Para actualizar, cambiá `TIENDA_VERSION` al tag nuevo y volvé a desplegar el stack.

| Volumen | Montaje | Contenido |
|---|---|---|
| `nop_appdata` | `/app/App_Data` | Conexión a la base, claves, plugins instalados. **Crítico.** |
| `nop_images` | `/app/wwwroot/images` | Fotos de productos. |
| `nop_plugins` | `/app/Plugins` | Se regenera desde la imagen en cada arranque. |

> [!IMPORTANT]
> Lo que se sube desde el admin fuera de esos volúmenes se pierde en el próximo deploy. Por ejemplo: plugins, o el favicon en `wwwroot/icons`. Esos cambios van en el repo.

La guía completa (prerrequisitos, migración desde la imagen oficial, troubleshooting) está en [`dev/DEPLOY.md`](dev/DEPLOY.md).

---

## 🧬 Migraciones Antares

Los cambios de datos (settings, textos, topics) se hacen con migraciones en `src/Presentation/Nop.Web.Framework/Migrations/Antares/`. nopCommerce las aplica solas al arrancar, así que dev, QA y producción quedan iguales.

- Cada migración corre **una sola vez**: si ya se aplicó, para cambiar algo hay que crear una nueva.
- No pisan lo que se haya editado a mano en el admin, salvo que la migración lo diga explícitamente.
- Con **un solo idioma publicado**, nopCommerce ignora las traducciones de topics y productos y muestra el valor base. Por eso los textos en español se guardan también como valor base.

---

## 🎨 Temas

Los 4 temas parten de `DefaultClean`:

1. `styles.css` de DefaultClean como base.
2. `antares-core.css`: tokens `--ant-*` y recoloreado generado. **Es idéntico en los 4 temas**: si lo cambiás, cambialo en todos.
3. `theme.css`: los valores de cada tema.
4. Solo en `AntaresNoche`: `dark.css`, generado a partir de los colores de DefaultClean.

> [!WARNING]
> Si una actualización de nopCommerce cambia el `styles.css` de DefaultClean, hay que regenerar los bloques generados de `antares-core.css` y `dark.css`.

**Paleta:** verde `#7bd51d`, gris `#959595`; `#f72585`, `#51c9ef` y `#3a0ca3` solo para destacar. Tipografías **Montserrat** (títulos) e **IBM Plex Sans** (texto).

---

## 📝 Contenido editable

Los textos institucionales son *topics* de nopCommerce y se editan en **Admin → Gestión de contenido → Temas** (`/Admin/Topic/List`).

| Topic | Dónde aparece |
|---|---|
| `LoginRegistrationInfo` | Página de login |
| `ApplyVendor` | Solicitud de cuenta de proveedor |
| `ShippingInfo`, `PrivacyInfo`, `ConditionsOfUse`, `AboutUs` | Pie de página |

---

## ⚖️ Licencia

Basado en **nopCommerce**, bajo la [nopCommerce Public License 4.0](LICENSE.md): GNU AGPL v3 más la obligación de mantener el texto *"Powered by nopCommerce"* en todas las páginas, salvo que se compre la licencia de remoción.

---

<p align="center">
  <img width="60" src="assets/logo.svg" alt="Antares"><br>
  Hecho con 💚 por <b>Antares Automation</b>
</p>
