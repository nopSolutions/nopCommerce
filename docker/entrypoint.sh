#!/bin/sh
# Container entrypoint for the store image.
#
# /app/Plugins is usually mounted as a volume (nop_plugins). A volume keeps its old
# content and hides the plugins shipped in a new image, so after a release the store
# kept loading plugin builds compiled for another version of the code, which can break
# every page (MissingMethodException). The image keeps its own plugins in
# /app/Plugins.image, and they replace the content of /app/Plugins on every start.
# Plugins uploaded from the admin area are therefore lost on restart: add them to the
# repository instead.

image_plugins=/app/Plugins.image
plugins=/app/Plugins

if [ -d "$image_plugins" ]; then
    if find "$plugins" -mindepth 1 -maxdepth 1 -exec rm -rf {} + \
        && cp -a "$image_plugins/." "$plugins/"; then
        echo "nop-entrypoint: plugins refreshed from the image"
    else
        echo "nop-entrypoint: WARNING could not refresh $plugins (check that the volume belongs to uid 1654)" >&2
    fi
fi

exec dotnet Nop.Web.dll "$@"
