# create the build instance 
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build

ARG TARGETPLATFORM
ARG BUILDPLATFORM
ARG TARGETARCH

WORKDIR /src                                                                    
COPY ./src ./

# build solution   
RUN dotnet build NopCommerce.sln --no-incremental -c Release

# publish project
WORKDIR /src/Presentation/Nop.Web   
RUN dotnet publish Nop.Web.csproj -c Release -o /app/published

WORKDIR /app/published

RUN mkdir logs bin
RUN chown -R app:app /app

RUN chmod 775 App_Data \
              App_Data/DataProtectionKeys \
              bin \
              logs \
              Plugins \
              wwwroot/bundles \
              wwwroot/db_backups \
              wwwroot/files/exportimport \
              wwwroot/icons \
              wwwroot/images \
              wwwroot/images/thumbs \
              wwwroot/images/uploaded \
			  wwwroot/sitemaps

# keep only the native assets for the runtime image (Alpine = linux-musl);
# the other RIDs (win, osx, glibc, arm...) add ~600 MB that are never loaded
RUN case "$TARGETARCH" in amd64) RID_ARCH=x64 ;; *) RID_ARCH="$TARGETARCH" ;; esac \
    && find runtimes -mindepth 1 -maxdepth 1 -type d \
         ! -name "linux-musl-$RID_ARCH" ! -name unix -exec rm -rf {} +

# plugins the store doesn't use are not shipped, so they don't slow down the start;
# uninstall a plugin in the admin area before adding it to this list
ARG UNUSED_PLUGINS="ExternalAuth.Facebook MultiFactorAuth.GoogleAuthenticator Shipping.UPS Tax.Avalara Widgets.FacebookPixel Misc.AzureBlob Misc.CloudflareImages"
RUN for plugin in $UNUSED_PLUGINS; do rm -rf "Plugins/$plugin"; done

# split the output into several layers: the registry rejects big blobs
# (413 Payload Too Large), and code-only releases don't re-upload the libraries
RUN mkdir -p /app/layers/runtimes /app/layers/libs/wwwroot /app/layers/plugins \
    && mv runtimes /app/layers/runtimes/ \
    && mv wwwroot/lib_npm /app/layers/libs/wwwroot/ \
    && mv Plugins /app/layers/plugins/Plugins.image \
    && mkdir Plugins && chown app:app Plugins && chmod 775 Plugins

# create the runtime instance
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime 

# add globalization support
RUN apk add --no-cache icu-libs icu-data-full
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

# installs required packages
RUN apk add tiff --no-cache --repository https://dl-cdn.alpinelinux.org/alpine/edge/main/ --allow-untrusted
RUN apk add libgdiplus --no-cache --repository https://dl-cdn.alpinelinux.org/alpine/edge/community/ --allow-untrusted
RUN apk add libc-dev tzdata gcompat --no-cache

WORKDIR /app

COPY --from=build /app/layers/runtimes/ .
COPY --from=build /app/layers/libs/ .
COPY --from=build /app/layers/plugins/ .
COPY --from=build /app/published .

# the plugins of this image live in Plugins.image; the entrypoint copies them into
# Plugins (usually the nop_plugins volume) on every start
COPY --chmod=755 docker/entrypoint.sh /usr/local/bin/nop-entrypoint.sh

ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80

USER app
ENTRYPOINT ["nop-entrypoint.sh"]