using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using InvestCAIXA.Application.Interfaces;
using InvestCAIXA.Application.DTOs;

namespace InvestCAIXA.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SimulacoesController : ControllerBase
    {
        private readonly ISimulacaoService _simulacaoService;

        public SimulacoesController(ISimulacaoService simulacaoService)
        {
            _simulacaoService = simulacaoService;
        }

        /// <summary>
        /// Realiza uma simulação de investimento para o cliente autenticado
        /// O ClienteId é extraído automaticamente do token JWT
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SimulacaoRequestDto request, CancellationToken cancellationToken)
        {
            if (request is null) return BadRequest("Requisição inválida.");

            try
            {
                // Extrai o ClienteId do token JWT (usuário autenticado)
                var clienteIdClaim = User.FindFirst("ClienteId")?.Value;
                
                // Fallback: tenta pegar do NameIdentifier se ClienteId não existir
                if (string.IsNullOrEmpty(clienteIdClaim))
                {
                    clienteIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                }
                
                if (string.IsNullOrEmpty(clienteIdClaim) || !Guid.TryParse(clienteIdClaim, out var clienteId))
                {
                    return Unauthorized(new { 
                        Message = "Token inválido ou ClienteId não encontrado.",
                        Hint = "Faça login novamente para obter um token válido"
                    });
                }

                var resultado = await _simulacaoService.SimularAsync(request, clienteId, cancellationToken);
                
                // Retorna Created com o resultado da simulação
                return CreatedAtAction(nameof(GetMinhasSimulacoes), null, resultado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Erro interno ao processar a simulação.");
            }
        }

        /// <summary>
        /// Retorna todas as simulações realizadas pelo cliente autenticado
        /// </summary>
        [HttpGet("minhas-simulacoes")]
        public async Task<IActionResult> GetMinhasSimulacoes(CancellationToken cancellationToken)
        {
            try
            {
                // Extrai o ClienteId do token JWT
                var clienteIdClaim = User.FindFirst("ClienteId")?.Value;
                
                // Fallback: tenta pegar do NameIdentifier se ClienteId não existir
                if (string.IsNullOrEmpty(clienteIdClaim))
                {
                    clienteIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                }
                
                if (string.IsNullOrEmpty(clienteIdClaim) || !Guid.TryParse(clienteIdClaim, out var clienteId))
                {
                    // Retorna info de debug
                    var claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();
                    return BadRequest(new { 
                        Message = "Token inválido ou ClienteId não encontrado.",
                        ClienteIdClaim = clienteIdClaim,
                        AllClaims = claims,
                        Hint = "Faça login novamente para obter um token atualizado com ClienteId"
                    });
                }

                var historico = await _simulacaoService.HistoricoPorClienteAsync(clienteId, cancellationToken);
                return Ok(new { 
                    ClienteId = clienteId,
                    TotalSimulacoes = historico.Count(),
                    Simulacoes = historico 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Erro interno ao recuperar histórico.", Error = ex.Message });
            }
        }

        /// <summary>
        /// Retorna os valores simulados para cada produto em cada dia
        /// </summary>
        [HttpGet("produto/{produtoId}/dia")]
        public async Task<IActionResult> GetSimulacoesPorProdutoEDia(int produtoId, [FromQuery] DateTime data, CancellationToken cancellationToken)
        {
            try
            {
                var simulacoes = await _simulacaoService.SimulacoesPorProdutoEDiaAsync(produtoId, data, cancellationToken);
                return Ok(simulacoes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}



