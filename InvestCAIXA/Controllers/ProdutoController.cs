using Microsoft.AspNetCore.Mvc;
using InvestCAIXA.Domain.Interfaces;

namespace InvestCAIXA.Controllers
{
    [ApiController]
    [Route("api/produtos")]
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoRepository _produtoRepo;

        public ProdutoController(IProdutoRepository produtoRepo)
        {
            _produtoRepo = produtoRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var produtos = await _produtoRepo.GetAllAsync();
            return Ok(produtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var produto = await _produtoRepo.GetByIdAsync(id);
            if (produto == null) return NotFound();
            return Ok(produto);
        }

        /// <summary>
        /// Retorna produtos recomendados para um perfil de risco específico
        /// </summary>
        [HttpGet("recomendados/{perfilId}")]
        public async Task<IActionResult> GetRecomendadosPorPerfil(int perfilId)
        {
            var produtos = await _produtoRepo.GetAllAsync();

            // Filtrar produtos baseado no perfil de risco
            var produtosFiltrados = perfilId switch
            {
                1 => produtos.Where(p => p.TaxaAnualPercent <= 10).ToList(), // Conservador: Poupança
                2 => produtos.Where(p => p.TaxaAnualPercent > 10 && p.TaxaAnualPercent <= 18).ToList(), // Moderado: Fundos Variáveis
                3 => produtos.Where(p => p.TaxaAnualPercent > 18).ToList(), // Arrojado: Fundo de Ações
                _ => produtos.ToList() // Se perfil não reconhecido, retorna todos
            };

            return Ok(produtosFiltrados);
        }
    }
}
