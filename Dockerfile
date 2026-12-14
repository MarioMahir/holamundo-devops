# Etapa 1: compilar y publicar
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/HolaMundo/HolaMundo.csproj HolaMundo/
RUN dotnet restore HolaMundo/HolaMundo.csproj
COPY src/HolaMundo/ HolaMundo/
RUN dotnet publish HolaMundo/HolaMundo.csproj -c Release -o /app --no-restore

# Etapa 2: imagen final solo con el runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ARG APP_VERSION=local
ENV APP_VERSION=$APP_VERSION
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "HolaMundo.dll"]
