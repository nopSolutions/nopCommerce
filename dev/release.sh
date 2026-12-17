#!/usr/bin/env bash
# release.sh — Construir y subir la imagen de la tienda (nopCommerce) al registry de Antares
# Publica dos tags: el de la versión (por defecto, el tag git del último commit) y 'latest'.

set -e

REGISTRY="registry.antaresautomation.com"
DEFAULT_IMAGE="antares-tienda"

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
if [[ "$SCRIPT_DIR" == */dev ]]; then
    REPO_ROOT="$(dirname "$SCRIPT_DIR")"
else
    REPO_ROOT="$SCRIPT_DIR"
fi
cd "$REPO_ROOT"

echo ""
echo "=============================="
echo "  ANTARES-TIENDA — Release Build"
echo "=============================="
echo ""

# — Nombre de imagen
read -r -p "  Nombre de la imagen [default: $DEFAULT_IMAGE]: " image_input
IMAGE_NAME="${image_input:-$DEFAULT_IMAGE}"
IMAGE="$REGISTRY/$IMAGE_NAME"

# — Tag: el tag git del último commit; si no tiene, git describe (tag más cercano + commits + sha)
if ! GIT_TAG="$(git describe --tags --exact-match HEAD 2>/dev/null)"; then
    GIT_TAG="$(git describe --tags --always)"
    echo "  El último commit no tiene tag git; se propone '$GIT_TAG'."
fi
# Cambios sin commitear: el commit no identifica el contenido, se agrega fecha para no pisar una release anterior
if [ -n "$(git status --porcelain --untracked-files=no)" ]; then
    GIT_TAG="$GIT_TAG-dirty-$(date +%Y%m%d%H%M)"
    echo "  Hay cambios sin commitear; se propone '$GIT_TAG'."
fi
read -r -p "  Tag de la imagen [default: $GIT_TAG]: " version_input
VERSION="${version_input:-$GIT_TAG}"
if ! [[ "$VERSION" =~ ^[A-Za-z0-9_][A-Za-z0-9_.-]{0,127}$ ]]; then
    echo "  ERROR: '$VERSION' no es un tag de Docker válido."
    exit 1
fi
TAGS=("$VERSION")
[ "$VERSION" != "latest" ] && TAGS+=("latest")

echo ""
echo "  Imagen: $IMAGE"
echo "  Tags:   ${TAGS[*]}"
echo ""

# — Carpeta release/
mkdir -p "$REPO_ROOT/release"

# — Docker login
echo "[ 1/4 ] Login al registry..."
docker login "$REGISTRY" || { echo "  ERROR: No se pudo autenticar. Abortando."; exit 1; }

# — Build (contexto = raíz del repo; usa docker/Dockerfile.dockerignore)
echo ""
echo "[ 2/4 ] Construyendo imagen..."
tag_args=()
for tag in "${TAGS[@]}"; do tag_args+=(-t "${IMAGE}:${tag}"); done
docker build --no-cache \
    -f docker/Dockerfile \
    "${tag_args[@]}" \
    .

# — Guardar en release/
TAR_FILE="release/${IMAGE_NAME}-${VERSION}.tar"
echo ""
echo "[ 3/4 ] Guardando imagen en release/..."
docker save "${IMAGE}:${VERSION}" -o "$TAR_FILE"
echo "  $TAR_FILE"

# — Push
echo ""
echo "[ 4/4 ] Subiendo al registry..."
for tag in "${TAGS[@]}"; do
    docker push "${IMAGE}:${tag}"
done

# — Resumen
echo ""
echo "=============================="
echo "  Publicación completada"
echo "=============================="
for tag in "${TAGS[@]}"; do echo "  Imagen -> ${IMAGE}:${tag}"; done
echo ""
echo "  Archivo en release/:"
echo "    $TAR_FILE"
echo ""
echo "  Desplegar en QA: ver dev/DEPLOY.md"
echo ""
