var builder = WebApplication.CreateBuilder(args);

// Render (y otros proveedores) indican el puerto con la variable PORT
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();

var version = Environment.GetEnvironmentVariable("APP_VERSION") ?? "local";

app.MapGet("/", () => Results.Content($$"""
<!DOCTYPE html>
<html lang="es">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>Hola Mundo - DevOps</title>
  <style>
    body { font-family: Segoe UI, sans-serif; display: grid; place-items: center; height: 100vh; margin: 0; background: #0f172a; color: #f8fafc; }
    h1 { font-size: 3rem; margin: 0; }
    p { color: #94a3b8; }
    code { color: #38bdf8; }
  </style>
</head>
<body>
  <div style="text-align:center">
    <h1>¡Hola Mundo!</h1>
    <p>App ASP.NET Core corriendo en un contenedor Docker</p>
    <p>Versión: <code>{{version}}</code></p>
  </div>
</body>
</html>
""", "text/html; charset=utf-8"));

app.MapGet("/health", () => Results.Ok(new { status = "ok", version }));

app.Run();
