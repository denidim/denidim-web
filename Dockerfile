# ---- Build stage ----
# No "syntax" line at the top: it makes every build fetch a newer Dockerfile
# reader from Docker Hub first, which nothing here needs, and a build then fails
# whenever Docker Hub does. The base images are Microsoft's, from mcr.microsoft.com.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# The build settings and the eight projects' files first, so that `dotnet
# restore` is a Docker layer of its own: it runs again only when a package or a
# reference between the projects changes, not on every change to the code. The
# web project names the other seven, so restoring it restores them all. The
# tests are not part of the image.
COPY src/Directory.Build.props src/Directory.Packages.props src/Rules.ruleset src/stylecop.json src/
COPY src/DenidimWeb.Common/DenidimWeb.Common.csproj src/DenidimWeb.Common/
COPY src/Data/DenidimWeb.Data.Common/DenidimWeb.Data.Common.csproj src/Data/DenidimWeb.Data.Common/
COPY src/Data/DenidimWeb.Data.Models/DenidimWeb.Data.Models.csproj src/Data/DenidimWeb.Data.Models/
COPY src/Data/DenidimWeb.Data/DenidimWeb.Data.csproj src/Data/DenidimWeb.Data/
COPY src/Services/DenidimWeb.Services.Data/DenidimWeb.Services.Data.csproj src/Services/DenidimWeb.Services.Data/
COPY src/Services/DenidimWeb.Services.Messaging/DenidimWeb.Services.Messaging.csproj src/Services/DenidimWeb.Services.Messaging/
COPY src/Web/DenidimWeb.Web.ViewModels/DenidimWeb.Web.ViewModels.csproj src/Web/DenidimWeb.Web.ViewModels/
COPY src/Web/DenidimWeb.Web/DenidimWeb.Web.csproj src/Web/DenidimWeb.Web/

# Restored and published for the one platform this image runs on ("-r"). Told
# no platform, the publish carries the native libraries of every platform the
# packages support, Windows and macOS among them, and the image is about three
# times the size.
RUN dotnet restore src/Web/DenidimWeb.Web/DenidimWeb.Web.csproj -r linux-x64

# Now the code itself. "--self-contained false": .NET itself is not packed in,
# it comes with the base image of the runtime stage below.
COPY src/ src/
RUN dotnet publish src/Web/DenidimWeb.Web/DenidimWeb.Web.csproj -c Release -r linux-x64 --self-contained false -o /app/publish --no-restore

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# The base image comes with a user that has no rights of its own, "app", but
# does not switch to it: a container runs as root unless told otherwise. /keys
# is where the server mounts the volume that keeps the keys signing the
# administrator's sign-in and the forms (DataProtection:KeysPath). A new, empty
# volume takes its owner from the folder it is mounted over, so the folder is
# made here and handed to that user before the switch.
RUN mkdir /keys && chown $APP_UID /keys
USER $APP_UID

# ASPNETCORE_HTTP_PORTS is 8080 on this base image already. Written out here so
# that the port the image exposes and the port the site listens on cannot drift
# apart unnoticed.
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "DenidimWeb.Web.dll"]
