using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using InvestCAIXA.Domain.Interfaces;
using InvestCAIXA.DTOs;
using System.Threading.Tasks;

namespace InvestCAIXA.Controllers
{
    [ApiController]
    [Route("api/perfis")]
    public class PerfilController : ControllerBase
    {
        private readonly IPerfilRiscoRepository _perfilRepo;
        private readonly IClienteRepository _clienteRepo;

        public PerfilController(IPerfilRiscoRepository perfilRepo, IClienteRepository clienteRepo)
        {
            _perfilRepo = perfilRepo;
            _clienteRepo = clienteRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var perfis = await _perfilRepo.GetAllAsync();
            return Ok(perfis);
        }

        /// <summary>
        /// Processar questionário de perfil de investidor para o cliente autenticado
        /// </summary>
        [HttpPost("questionario")]
        [Authorize]
        public async Task<IActionResult> ProcessarQuestionario([FromBody] QuestionarioRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Extrai ClienteId do token JWT
            var clienteIdClaim = User.FindFirst("ClienteId")?.Value;
            if (string.IsNullOrEmpty(clienteIdClaim) || !Guid.TryParse(clienteIdClaim, out var clienteId))
            {
                return Unauthorized(new { Message = "Token inválido ou ClienteId não encontrado" });
            }

            // Verificar se cliente existe
            var cliente = await _clienteRepo.GetByIdAsync(clienteId);
            if (cliente == null)
            {
                return NotFound(new { Message = "Cliente não encontrado" });
            }

            // Calcular pontuação baseada nas respostas
            int pontuacao = CalcularPontuacao(request);

            // Determinar perfil baseado na pontuação
            // Conservador: 5-9 pontos
            // Moderado: 10-17 pontos
            // Arrojado: 18-25 pontos
            int perfilId;
            string perfilNome;
            string perfilDescricao;

            if (pontuacao <= 9)
            {
                perfilId = 1; // Conservador
                perfilNome = "Conservador";
                perfilDescricao = "Perfil que prioriza segurança e liquidez, com baixa tolerância a riscos";
            }
            else if (pontuacao <= 17)
            {
                perfilId = 2; // Moderado
                perfilNome = "Moderado";
                perfilDescricao = "Perfil equilibrado, busca crescimento com risco controlado";
            }
            else
            {
                perfilId = 3; // Arrojado
                perfilNome = "Arrojado";
                perfilDescricao = "Perfil agressivo, busca máxima rentabilidade aceitando maiores riscos";
            }

            // Atualizar perfil do cliente no banco
            try
            {
                await _clienteRepo.UpdatePerfilRiscoAsync(clienteId, perfilId);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Erro ao atualizar perfil", Error = ex.Message });
            }

            return Ok(new QuestionarioResponseDto
            {
                ClienteId = clienteId,
                PontuacaoTotal = pontuacao,
                PerfilRiscoId = perfilId,
                PerfilNome = perfilNome,
                PerfilDescricao = perfilDescricao
            });
        }

        private int CalcularPontuacao(QuestionarioRequestDto request)
        {
            int pontos = 0;

            // Pergunta 1: Objetivo ao investir
            pontos += request.Pergunta1 switch
            {
                1 => 2,  // Preservar capital
                2 => 5,  // Crescimento moderado
                3 => 8,  // Máximo crescimento
                _ => 0
            };

            // Pergunta 2: Prazo do investimento
            pontos += request.Pergunta2 switch
            {
                1 => 2,  // Menos de 1 ano
                2 => 5,  // 1 a 3 anos
                3 => 8,  // Mais de 3 anos
                _ => 0
            };

            // Pergunta 3: Reação a perdas
            pontos += request.Pergunta3 switch
            {
                1 => 2,  // Venderia tudo
                2 => 5,  // Aguardaria recuperação
                3 => 8,  // Investiria mais
                _ => 0
            };

            // Pergunta 4: Prioridade
            pontos += request.Pergunta4 switch
            {
                1 => 1,  // Liquidez
                2 => 4,  // Equilíbrio
                3 => 7,  // Máxima rentabilidade
                _ => 0
            };

            return pontos;
        }
    }
}
