#!/usr/bin/env bash
# dev/dev-start.sh
# Levanta el entorno local de nopCommerce (Antares) en Docker (Linux/Mac).
# Uso: desde la raíz del repo → bash dev/dev-start.sh
#      o desde dev/            → bash dev-start.sh

set -euo pipefail

# Siempre operar desde la raíz del repo
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(dirname "$SCRIPT_DIR")"
cd "$REPO_ROOT"
export COMPOSE_FILE="docker/docker-compose.dev.yml"
[ -f ".env" ] && export COMPOSE_ENV_FILES="$REPO_ROOT/.env"

GREEN='\033[0;32m'; CYAN='\033[0;36m'; RED='\033[0;31m'; YELLOW='\033[1;33m'; NC='\033[0m'
step()  { echo -e "\n${CYAN}[>>] $1${NC}"; }
ok()    { echo -e "${GREEN}[OK] $1${NC}"; }
fail()  { echo -e "${RED}[!!] $1${NC}"; exit 1; }

wait_healthy() {
    local service="$1" label="$2" max="${3:-150}"
    local elapsed=0 interval=5 container status state
    container=$(docker compose ps -q "$service")
    while [ $elapsed -lt $max ]; do
        status=$(docker inspect --format="{{.State.Health.Status}}" "$container" 2>/dev/null || echo "")
        state=$(docker inspect --format="{{.State.Status}}" "$container" 2>/dev/null || echo "")
        [ "$status" = "healthy" ] && { ok "$label healthy tras ${elapsed}s."; return; }
        if [ "$state" = "exited" ] || [ "$state" = "dead" ] || { [ "$state" = "restarting" ] && [ $elapsed -gt 10 ]; }; then
            echo -e "${RED}[!!] $label terminó con error. Últimos logs:${NC}"
            docker compose logs --tail=40 "$service"
            fail "$label falló (estado: $state)."
        fi
        printf "  %3ds  %s: %s\n" "$elapsed" "$label" "${status:-iniciando...}"
        sleep $interval
        elapsed=$((elapsed + interval))
    done
    echo -e "${RED}[!!] Timeout — últimos logs de $label:${NC}"
    docker compose logs --tail=40 "$service"
    fail "$label no alcanzó estado healthy en ${max}s."
}

# Leer .env (mismos defaults que docker-compose.dev.yml)
APP_PORT="8080"; DB_USER="nopcommerce"; DB_PASS="nopcommerce_dev"; DB_NAME="nopcommerce"
if [ -f ".env" ]; then
    while IFS='=' read -r key val; do
        case "$key" in
            APP_PORT)    APP_PORT="$val" ;;
            DB_USER)     DB_USER="$val"  ;;
            DB_PASSWORD) DB_PASS="$val"  ;;
            DB_NAME)     DB_NAME="$val"  ;;
        esac
    done < <(grep -v '^#' .env | grep '=')
fi
APP_URL="http://localhost:${APP_PORT}"

# ─── 1. Limpiar ───────────────────────────────────────────────────────────────
step "Bajando contenedores existentes..."
read -r -p "  ¿Borrar volúmenes (base de datos, App_Data e imágenes)? Se perderán todos los datos y habrá que reinstalar [s/N]: " resp
if [[ "$resp" =~ ^[sS]$ ]]; then
    docker compose down -v
else
    docker compose down
fi

# ─── 2. Build ─────────────────────────────────────────────────────────────────
step "Construyendo imagen de nopCommerce (dotnet build + publish)..."
docker compose build

# ─── 3. Solo DB ───────────────────────────────────────────────────────────────
step "Iniciando base de datos..."
docker compose up -d db
wait_healthy "db" "MySQL" 120

# ─── 4. Web ───────────────────────────────────────────────────────────────────
step "Iniciando nopCommerce..."
docker compose up -d web
wait_healthy "web" "nopCommerce" 240

# ─── 5. ¿Instalado? ───────────────────────────────────────────────────────────
# Si la tienda no está instalada, nopCommerce redirige todo a /install.
redirect=$(curl -s -o /dev/null -w "%{redirect_url}" "$APP_URL/" || echo "")

# ─── Listo ────────────────────────────────────────────────────────────────────
echo ""
echo -e "${GREEN}════════════════════════════════════════${NC}"
echo -e "${GREEN}  Entorno listo${NC}"
echo -e "${GREEN}  Tienda:  ${APP_URL}${NC}"
echo -e "${GREEN}  Admin:   ${APP_URL}/admin${NC}"
if [[ "$redirect" == */install* ]]; then
    echo ""
    echo -e "${YELLOW}  Tienda sin instalar → completar ${APP_URL}/install con:${NC}"
    echo -e "${YELLOW}    Base de datos:  MySQL${NC}"
    echo -e "${YELLOW}    Servidor:       db${NC}"
    echo -e "${YELLOW}    Base:           ${DB_NAME}${NC}"
    echo -e "${YELLOW}    Usuario / pass: ${DB_USER} / ${DB_PASS}${NC}"
    echo -e "${YELLOW}    (Sin marcar 'Create database': ya existe)${NC}"
fi
echo -e "${GREEN}════════════════════════════════════════${NC}"
echo ""
