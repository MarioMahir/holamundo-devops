using HolaMundo;

var builder = WebApplication.CreateBuilder(args);

// Render (y otros proveedores) indican el puerto con la variable PORT
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();

var version = Saludo.ObtenerVersion(Environment.GetEnvironmentVariable("APP_VERSION"));

app.MapGet("/", () => Results.Content(Saludo.GenerarHtml(version), "text/html; charset=utf-8"));
app.MapGet("/health", () => Results.Ok(new { status = "ok", version }));

app.Run();

// Permite que las pruebas levanten la app con WebApplicationFactory
public partial class Program { }
