
using Microsoft.AspNetCore.Mvc;

namespace EventMaster.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TesteController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            mensagem = "EventMaster API funcionando!",
            status = "Online"
        });
    }
}
