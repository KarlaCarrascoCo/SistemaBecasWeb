using Microsoft.AspNetCore.Mvc;
using SistemaBecasWeb.Models;
using SistemaBecasWeb.Services;

namespace SistemaBecasWeb.Controllers
{
    [Route("api/becas")]
    [ApiController]
    public class ApiBecasController : ControllerBase
    {
        private readonly BecaService _becaService;

        public ApiBecasController(BecaService becaService)
        {
            _becaService = becaService;
        }

        [HttpPost("evaluar")]
        public IActionResult Evaluar([FromBody] SolicitudBeca solicitud)
        {
            _becaService.EvaluarSolicitud(solicitud);

            return Ok(new
            {
                puntaje = solicitud.Puntaje,
                resultado = solicitud.Resultado
            });
        }
    }
}