# dev/dev-start.ps1
# Levanta el entorno local de nopCommerce (Antares) en Docker (Windows).
# Uso: desde la raíz del repo → .\dev\dev-start.ps1   (o: dev start)
#      o desde dev/            → .\dev-start.ps1

$ErrorActionPreference = "Stop"

# Siempre operar desde la raíz del repo
$repoRoot = if ($PSScriptRoot -match '\\dev$') { Split-Path $PSScriptRoot -Parent } else { $PSScriptRoot }
Set-Location $repoRoot
$env:COMPOSE_FILE = "docker/docker-compose.dev.yml"
if (Test-Path ".env") { $env:COMPOSE_ENV_FILES = (Resolve-Path ".env").Path }

function Write-Step { param($msg) Write-Host "`n[>>] $msg" -ForegroundColor Cyan }
function Write-Ok   { param($msg) Write-Host "[OK] $msg"   -ForegroundColor Green }
function Write-Fail { param($msg) Write-Host "[!!] $msg"   -ForegroundColor Red; exit 1 }

function Wait-Healthy {
    param($service, $label, [int]$maxSeconds = 150)
    $elapsed = 0; $interval = 5
    $container = docker compose ps -q $service
    while ($elapsed -lt $maxSeconds) {
        $status = docker inspect --format="{{.State.Health.Status}}" $container 2>$null
        $state  = docker inspect --format="{{.State.Status}}"        $container 2>$null
        if ($status -eq "healthy") {
            Write-Ok "$label healthy tras $elapsed s."
            return
        }
        if ($state -in @("exited", "dead") -or ($state -eq "restarting" -and $elapsed -gt 10)) {
            Write-Host "`n[!!] $label terminó con error. Últimos logs:" -ForegroundColor Red
            docker compose logs --tail=40 $service
            Write-Fail "$label falló (estado: $state)."
        }
        Write-Host ("  {0,3}s  {1}: {2}" -f $elapsed, $label, ($status ?? "iniciando...")) -ForegroundColor DarkGray
        Start-Sleep -Seconds $interval
        $elapsed += $interval
    }
    Write-Host "`n[!!] Timeout — últimos logs de ${label}:" -ForegroundColor Red
    docker compose logs --tail=40 $service
    Write-Fail "$label no alcanzó estado healthy en $maxSeconds s."
}

# Leer .env (mismos defaults que docker-compose.dev.yml)
$appPort = "8080"; $dbUser = "nopcommerce"; $dbPass = "nopcommerce_dev"; $dbName = "nopcommerce"
if (Test-Path ".env") {
    Get-Content ".env" | ForEach-Object {
        if ($_ -match "^APP_PORT=(.+)$")    { $appPort = $matches[1].Trim() }
        if ($_ -match "^DB_USER=(.+)$")     { $dbUser  = $matches[1].Trim() }
        if ($_ -match "^DB_PASSWORD=(.+)$") { $dbPass  = $matches[1].Trim() }
        if ($_ -match "^DB_NAME=(.+)$")     { $dbName  = $matches[1].Trim() }
    }
}
$appUrl = "http://localhost:$appPort"

# ─── 1. Limpiar ───────────────────────────────────────────────────────────────
Write-Step "Bajando contenedores existentes..."
$resp = Read-Host "  ¿Borrar volúmenes (base de datos, App_Data e imágenes)? Se perderán todos los datos y habrá que reinstalar [s/N]"
if ($resp -match '^[sS]$') {
    docker compose down -v
} else {
    docker compose down
}
if ($LASTEXITCODE -ne 0) { Write-Fail "Fallo en 'docker compose down'" }

# ─── 2. Build ─────────────────────────────────────────────────────────────────
Write-Step "Construyendo imagen de nopCommerce (dotnet build + publish)..."
docker compose build
if ($LASTEXITCODE -ne 0) { Write-Fail "Fallo en 'docker compose build'" }

# ─── 3. Solo DB ───────────────────────────────────────────────────────────────
Write-Step "Iniciando base de datos..."
docker compose up -d db
if ($LASTEXITCODE -ne 0) { Write-Fail "Fallo al iniciar 'db'" }
Wait-Healthy "db" "MySQL" 120

# ─── 4. Web ───────────────────────────────────────────────────────────────────
Write-Step "Iniciando nopCommerce..."
docker compose up -d web
if ($LASTEXITCODE -ne 0) { Write-Fail "Fallo al iniciar 'web'" }
Wait-Healthy "web" "nopCommerce" 240

# ─── 5. ¿Instalado? ───────────────────────────────────────────────────────────
# Si la tienda no está instalada, nopCommerce redirige todo a /install.
$redirect = curl.exe -s -o NUL -w "%{redirect_url}" "$appUrl/"
$needsInstall = $redirect -match '/install'

# ─── Listo ────────────────────────────────────────────────────────────────────
Write-Host ""
Write-Host "════════════════════════════════════════" -ForegroundColor Green
Write-Host "  Entorno listo" -ForegroundColor Green
Write-Host "  Tienda:  $appUrl" -ForegroundColor Green
Write-Host "  Admin:   $appUrl/admin" -ForegroundColor Green
if ($needsInstall) {
    Write-Host "" -ForegroundColor Green
    Write-Host "  Tienda sin instalar → completar $appUrl/install con:" -ForegroundColor Yellow
    Write-Host "    Base de datos:  MySQL" -ForegroundColor Yellow
    Write-Host "    Servidor:       db" -ForegroundColor Yellow
    Write-Host "    Base:           $dbName" -ForegroundColor Yellow
    Write-Host "    Usuario / pass: $dbUser / $dbPass" -ForegroundColor Yellow
    Write-Host "    (Sin marcar 'Create database': ya existe)" -ForegroundColor Yellow
}
Write-Host "════════════════════════════════════════" -ForegroundColor Green
Write-Host ""
