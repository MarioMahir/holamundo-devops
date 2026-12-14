# Hola Mundo – Práctica DevOps CI/CD

App web "Hola Mundo" en ASP.NET Core (.NET 10) con pruebas unitarias, empaquetada con Docker, publicada en Docker Hub y desplegada en Render mediante GitHub Actions.

- **Imagen en Docker Hub:** https://hub.docker.com/r/mariomahir/holamundo-devops
- **App en producción (Render):** https://holamundo-devops-latest-n4g3.onrender.com/

## Estructura
```
src/HolaMundo/            App web (Program.cs, Saludo.cs)
tests/HolaMundo.Tests/    Pruebas unitarias (xUnit)
Dockerfile                Imagen multi-etapa (SDK para compilar, runtime para ejecutar)
.github/workflows/        Pipeline CI/CD
```

## Ejecutar local
```
dotnet run --project src/HolaMundo
```

## Pruebas unitarias
```
dotnet test
```
- `SaludoTests`: mensaje, versión por defecto y escape de HTML.
- `EndpointTests`: levanta la app en memoria y comprueba `/` y `/health`.

## Docker
```
docker build -t holamundo-devops .
docker run -d -p 8080:8080 holamundo-devops
```
Abrir http://localhost:8080 (salud: http://localhost:8080/health)

Desde Docker Hub:
```
docker run -d -p 8080:8080 mariomahir/holamundo-devops:latest
```

## CI/CD con GitHub Actions
El workflow `.github/workflows/ci-cd.yml` se ejecuta con cada push a `main` y tiene tres trabajos encadenados (si uno falla, los siguientes no se ejecutan):

1. **test**: instala .NET, instala dependencias (`dotnet restore`), compila y ejecuta las pruebas unitarias.
2. **build-and-push**: construye la imagen y la sube a Docker Hub con las etiquetas `latest` y el SHA del commit.
3. **deploy**: llama a la API de Render para desplegar esa imagen exacta (por digest) en producción y espera a que quede en vivo.

Secretos necesarios en el repositorio (Settings → Secrets and variables → Actions):

| Secreto | Valor |
|---|---|
| `DOCKERHUB_USERNAME` | usuario de Docker Hub |
| `DOCKERHUB_TOKEN` | Personal access token de Docker Hub (Read & Write) |
| `RENDER_API_KEY` | API key de Render |
| `RENDER_SERVICE_ID` | ID del web service en Render (`srv-...`) |
