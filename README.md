# Hola Mundo – Práctica DevOps

App web "Hola Mundo" en ASP.NET Core (.NET 10), empaquetada con Docker y publicada en Docker Hub.

## 1. Ejecutar local (sin Docker)
```
dotnet run
```

## 2. Construir la imagen
```
docker build -t holamundo-devops:1.0 .
```

## 3. Ejecutar el contenedor
```
docker run -d --name holamundo -p 8080:8080 holamundo-devops:1.0
```
Abrir http://localhost:8080 (salud: http://localhost:8080/health)

## 4. Subir a Docker Hub
```
docker login
docker tag holamundo-devops:1.0 mariomahir/holamundo-devops:1.0
docker tag holamundo-devops:1.0 mariomahir/holamundo-devops:latest
docker push mariomahir/holamundo-devops:1.0
docker push mariomahir/holamundo-devops:latest
```

## 5. Descargar y ejecutar desde Docker Hub (cualquier máquina)
```
docker run -d -p 8080:8080 mariomahir/holamundo-devops:latest
```

## 6. CI/CD con GitHub Actions
El workflow `.github/workflows/ci-cd.yml` se ejecuta con cada push a `main`:

1. **build-and-push**: construye la imagen y la sube a Docker Hub con las etiquetas `latest` y el SHA del commit.
2. **deploy**: llama a la API de Render para desplegar esa imagen exacta (por digest) en producción y espera a que quede en vivo.

Secretos necesarios en el repositorio (Settings → Secrets and variables → Actions):

| Secreto | Valor |
|---|---|
| `DOCKERHUB_USERNAME` | usuario de Docker Hub |
| `DOCKERHUB_TOKEN` | Personal access token de Docker Hub (Read & Write) |
| `RENDER_API_KEY` | API key de Render |
| `RENDER_SERVICE_ID` | ID del web service en Render (`srv-...`) |
