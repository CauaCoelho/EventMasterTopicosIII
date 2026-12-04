using Microsoft.AspNetCore.Mvc;

namespace EventMaster.Web.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
public sealed class PaginasController : Controller
{
    [HttpGet("/catalogo")]
    public IActionResult Catalogo() => Redirect("/index.html");

    [HttpGet("/login")]
    public IActionResult Login() => Redirect("/login.html" + Request.QueryString.Value);

    [HttpGet("/participante")]
    public IActionResult Participante() => Redirect("/participante.html");

    [HttpGet("/organizador")]
    public IActionResult Organizador() => Redirect("/organizador.html");

    [HttpGet("/administrativo")]
    public IActionResult Administrativo() => Redirect("/administrativo.html");

    [HttpGet("/acesso-administrativo")]
    public IActionResult AcessoAdministrativo() =>
        Redirect("/login?area=administrativa&returnUrl=%2Fadministrativo");

    [HttpGet("/eventos/{id:int}")]
    public IActionResult DetalhesDoEvento(int id) =>
        Redirect($"/detalhesDoEvento.html?id={id}");

    [HttpGet("/eventos/agrotech-2026")]
    public IActionResult DetalhesDoEventoLegado() => Redirect("/catalogo");
}
