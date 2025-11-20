using Microsoft.AspNetCore.Mvc;
using InvestCAIXA.Application.Services;
using InvestCAIXA.DTOs;

namespace InvestCAIXA.Controllers
{
    /// <summary>
    /// Controller responsável por expor dados de telemetria da API
    /// Retorna volumes de requisições e tempos de resposta para cada serviço
    /// </summary>
    [ApiController]
    [Route("api/telemetria")]
    public class TelemetriaController : ControllerBase
    {
        private readonly TelemetriaService _telemetriaService;

        public TelemetriaController(TelemetriaService telemetriaService)
        {
            _telemetriaService = telemetriaService;
        }

        /// <summary>
        /// Retorna dados de telemetria com volumes e tempos de resposta para cada serviço
        /// </summary>
        /// <returns>Objeto contendo métricas de todos os serviços e volumes do banco</returns>
        /// <response code="200">Retorna os dados de telemetria</response>
        [HttpGet]
        [ProducesResponseType(typeof(TelemetriaResponseDto), 200)]
        public async Task<IActionResult> ObterTelemetria()
        {
            var telemetria = await _telemetriaService.ObterTelemetriaAsync();
            return Ok(telemetria);
        }
    }
}
