namespace HolaMundo;

/// <summary>Lógica de la página de saludo, separada para poder probarla.</summary>
public static class Saludo
{
    public const string Mensaje = "¡Hola Mundo!";

    public static string ObtenerVersion(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? "local" : valor.Trim();

    public static string GenerarHtml(string version) => $$"""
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
    <h1>{{Mensaje}}</h1>
    <p>App ASP.NET Core corriendo en un contenedor Docker</p>
    <p>Versión: <code>{{System.Net.WebUtility.HtmlEncode(version)}}</code></p>
  </div>
</body>
</html>
""";
}
