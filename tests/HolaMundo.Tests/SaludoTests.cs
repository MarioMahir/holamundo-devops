using HolaMundo;

namespace HolaMundo.Tests;

public class SaludoTests
{
    [Fact]
    public void Mensaje_EsHolaMundo()
    {
        Assert.Equal("¡Hola Mundo!", Saludo.Mensaje);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ObtenerVersion_SinValor_DevuelveLocal(string? valor)
    {
        Assert.Equal("local", Saludo.ObtenerVersion(valor));
    }

    [Fact]
    public void ObtenerVersion_ConValor_LoDevuelveLimpio()
    {
        Assert.Equal("abc123", Saludo.ObtenerVersion("  abc123 "));
    }

    [Fact]
    public void GenerarHtml_ContieneMensajeYVersion()
    {
        var html = Saludo.GenerarHtml("v1.2.3");

        Assert.Contains("<h1>¡Hola Mundo!</h1>", html);
        Assert.Contains("v1.2.3", html);
    }

    [Fact]
    public void GenerarHtml_EscapaLaVersion()
    {
        var html = Saludo.GenerarHtml("<script>");

        Assert.DoesNotContain("<script>", html);
        Assert.Contains("&lt;script&gt;", html);
    }
}
