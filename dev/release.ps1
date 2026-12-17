#!/usr/bin/env pwsh
# release.ps1 — Construir y subir la imagen de la tienda (nopCommerce) al registry de Antares
# Publica dos tags: el de la versión (por defecto, el tag git del último commit) y 'latest'.

$REGISTRY      = "registry.antaresautomation.com"
$DEFAULT_IMAGE = "antares-tienda"

$repoRoot = if ($PSScriptRoot -match '\\dev$') { Split-Path $PSScriptRoot -Parent } else { $PSScriptRoot }
Set-Location $repoRoot

Write-Host ""
Write-Host "=============================="
Write-Host "  ANTARES-TIENDA — Release Build"
Write-Host "=============================="
Write-Host ""

# — Nombre de imagen
$imageInput = Read-Host "  Nombre de la imagen [default: $DEFAULT_IMAGE]"
$IMAGE_NAME = if ($imageInput.Trim() -eq "") { $DEFAULT_IMAGE } else { $imageInput.Trim() }
$IMAGE = "$REGISTRY/$IMAGE_NAME"

# — Tag: el tag git del último commit; si no tiene, git describe (tag más cercano + commits + sha)
$gitTag = git describe --tags --exact-match HEAD 2>$null
if (-not $gitTag) {
    $gitTag = git describe --tags --always 2>$null
    Write-Host "  El último commit no tiene tag git; se propone '$gitTag'." -ForegroundColor Yellow
}
# Cambios sin commitear: el commit no identifica el contenido, se agrega fecha para no pisar una release anterior
if (git status --porcelain --untracked-files=no) {
    $gitTag = "$gitTag-dirty-$(Get-Date -Format 'yyyyMMddHHmm')"
    Write-Host "  Hay cambios sin commitear; se propone '$gitTag'." -ForegroundColor Yellow
}
$versionInput = Read-Host "  Tag de la imagen [default: $gitTag]"
$VERSION = if ($versionInput.Trim() -eq "") { $gitTag } else { $versionInput.Trim() }
if ($VERSION -notmatch '^[A-Za-z0-9_][A-Za-z0-9_.-]{0,127}$') {
    Write-Host "  ERROR: '$VERSION' no es un tag de Docker válido." -ForegroundColor Red
    exit 1
}
$TAGS = @($VERSION, "latest") | Select-Object -Unique

Write-Host ""
Write-Host "  Imagen: $IMAGE"
Write-Host "  Tags:   $($TAGS -join ', ')"
Write-Host ""

# — Carpeta release/
if (-not (Test-Path "$repoRoot\release")) {
    New-Item -ItemType Directory "$repoRoot\release" | Out-Null
}

# — Docker login
Write-Host "[ 1/4 ] Login al registry..."
docker login $REGISTRY
if ($LASTEXITCODE -ne 0) {
    Write-Host "  ERROR: No se pudo autenticar. Abortando." -ForegroundColor Red
    exit 1
}

# — Build (contexto = raíz del repo; usa docker/Dockerfile.dockerignore)
Write-Host ""
Write-Host "[ 2/4 ] Construyendo imagen..."
docker build --no-cache `
    -f docker/Dockerfile `
    @($TAGS | ForEach-Object { "-t"; "${IMAGE}:$_" }) `
    .
if ($LASTEXITCODE -ne 0) { Write-Host "  ERROR: build fallido." -ForegroundColor Red; exit 1 }

# — Guardar en release/
$tarFile = "release\${IMAGE_NAME}-${VERSION}.tar"
Write-Host ""
Write-Host "[ 3/4 ] Guardando imagen en release/..."
docker save "${IMAGE}:${VERSION}" -o $tarFile
if ($LASTEXITCODE -ne 0) { Write-Host "  ERROR: docker save fallido." -ForegroundColor Red; exit 1 }
Write-Host "  $tarFile"

# — Push
Write-Host ""
Write-Host "[ 4/4 ] Subiendo al registry..."
foreach ($tag in $TAGS) {
    docker push "${IMAGE}:${tag}"
    if ($LASTEXITCODE -ne 0) { Write-Host "  ERROR: push de '$tag' fallido." -ForegroundColor Red; exit 1 }
}

# — Resumen
Write-Host ""
Write-Host "=============================="
Write-Host "  Publicacion completada"
Write-Host "=============================="
foreach ($tag in $TAGS) { Write-Host "  Imagen -> ${IMAGE}:${tag}" }
Write-Host ""
Write-Host "  Archivo en release/:"
Write-Host "    $tarFile"
Write-Host ""
Write-Host "  Desplegar en QA: ver dev/DEPLOY.md"
Write-Host ""
