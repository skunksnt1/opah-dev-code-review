# Dockerfile.cs - build & run do app C#
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
RUN dotnet new console -n DownloaderApp --framework net7.0 --force
WORKDIR /src/DownloaderApp
COPY Downloader.cs ./Program.cs
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/runtime:7.0
WORKDIR /app
COPY --from=build /app .
CMD ["dotnet", "DownloaderApp.dll"]
