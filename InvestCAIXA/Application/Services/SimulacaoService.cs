using InvestCAIXA.Application.DTOs;
using InvestCAIXA.Application.Interfaces;
using InvestCAIXA.Domain.Entities;
using InvestCAIXA.Domain.Interfaces;

namespace InvestCAIXA.Application.Services
{
    public class SimulacaoService : ISimulacaoService
    {
        private readonly IProdutoRepository _produtoRepo;
        private readonly ISimulacaoRepository _simRepo;
        private readonly IClienteRepository _clienteRepo;

        public SimulacaoService(IProdutoRepository produtoRepo, ISimulacaoRepository simRepo, IClienteRepository clienteRepo)
        {
            _produtoRepo = produtoRepo;
            _simRepo = simRepo;
            _clienteRepo = clienteRepo;
        }

        public async Task<SimulacaoResponseDto> SimularAsync(SimulacaoRequestDto request, Guid clienteId, CancellationToken cancellationToken = default)
        {
            if (request.Montante <= 0) throw new ArgumentException("Montante deve ser maior que 0");
            if (request.PrazoDias <= 0) throw new ArgumentException("Prazo deve ser maior que 0 dias");

            // Buscar cliente e seu perfil de risco (usando o clienteId do token)
            var cliente = await _clienteRepo.GetByIdAsync(clienteId);
            if (cliente == null)
                throw new InvalidOperationException("Cliente não encontrado");

            if (!cliente.PerfilRiscoId.HasValue)
                throw new InvalidOperationException("Cliente precisa responder o questionário de perfil antes de simular investimentos");

            // Buscar todos os produtos
            var produtos = await _produtoRepo.GetAllAsync(cancellationToken);

            // Mapear perfil diretamente ao produto específico
            // Perfil 1 (Conservador) -> Produto 1 (Poupança)
            // Perfil 2 (Moderado) -> Produto 2 (Fundos Variáveis)
            // Perfil 3 (Arrojado) -> Produto 3 (Fundo de Ações)
            int produtoIdRecomendado = cliente.PerfilRiscoId.Value;

            var candidato = produtos.FirstOrDefault(p => p.Id == produtoIdRecomendado);

            if (candidato == null)
            {
                string perfilNome = cliente.PerfilRiscoId.Value switch
                {
                    1 => "Conservador",
                    2 => "Moderado",
                    3 => "Arrojado",
                    _ => "Desconhecido"
                };
                throw new InvalidOperationException($"Nenhum produto disponível para o perfil {perfilNome}.");
            }

            // Validar se os parâmetros atendem aos requisitos mínimos do produto
            if (request.Montante < candidato.MontanteMinimo)
                throw new InvalidOperationException($"Montante mínimo para {candidato.Nome} é R$ {candidato.MontanteMinimo:N2}. Você informou R$ {request.Montante:N2}.");

            if (request.PrazoDias < candidato.PrazoMinimoDias)
                throw new InvalidOperationException($"Prazo mínimo para {candidato.Nome} é {candidato.PrazoMinimoDias} dias. Você informou {request.PrazoDias} dias.");

            if (request.PrazoDias > candidato.PrazoMaximoDias)
                throw new InvalidOperationException($"Prazo máximo para {candidato.Nome} é {candidato.PrazoMaximoDias} dias. Você informou {request.PrazoDias} dias.");

            var taxaAnual = candidato.TaxaAnualPercent / 100m;
            var anos = request.PrazoDias / 365m;
            var valorEstimado = request.Montante * (decimal)Math.Pow((double)(1 + taxaAnual), (double)anos);

            var entidade = new Simulacao
            {
                ClienteId = clienteId, // Usar o ClienteId do token JWT
                UsuarioId = 0, // Deprecated - manter zero para compatibilidade
                ProdutoId = candidato.Id,
                Montante = request.Montante,
                PrazoDias = request.PrazoDias,
                ValorEstimado = decimal.Round(valorEstimado, 2)
            };

            await _simRepo.AddAsync(entidade, cancellationToken);

            return new SimulacaoResponseDto
            {
                ProdutoId = candidato.Id,
                ProdutoNome = candidato.Nome,
                MontanteInvestido = request.Montante,
                PrazoDias = request.PrazoDias,
                ValorEstimado = entidade.ValorEstimado,
                TaxaAnualPercent = candidato.TaxaAnualPercent
            };
        }

        public async Task<IEnumerable<SimulacaoResponseDto>> HistoricoPorClienteAsync(Guid clienteId, CancellationToken cancellationToken = default)
        {
            var sims = await _simRepo.GetByClienteAsync(clienteId, cancellationToken);
            var produtos = (await _produtoRepo.GetAllAsync(cancellationToken)).ToDictionary(p => p.Id);

            return sims.Select(s => new SimulacaoResponseDto
            {
                ProdutoId = s.ProdutoId,
                ProdutoNome = produtos.TryGetValue(s.ProdutoId, out var p) ? p.Nome : "Produto desconhecido",
                MontanteInvestido = s.Montante,
                PrazoDias = s.PrazoDias,
                ValorEstimado = s.ValorEstimado,
                TaxaAnualPercent = produtos.TryGetValue(s.ProdutoId, out p) ? p.TaxaAnualPercent : 0
            }).ToList();
        }

        public async Task<IEnumerable<SimulacaoResponseDto>> SimulacoesPorProdutoEDiaAsync(int produtoId, DateTime data, CancellationToken cancellationToken = default)
        {
            var sims = await _simRepo.GetByProdutoEDiaAsync(produtoId, data, cancellationToken);
            var produto = await _produtoRepo.GetByIdAsync(produtoId, cancellationToken);

            if (produto == null)
                throw new InvalidOperationException("Produto não encontrado");

            return sims.Select(s => new SimulacaoResponseDto
            {
                ProdutoId = s.ProdutoId,
                ProdutoNome = produto.Nome,
                MontanteInvestido = s.Montante,
                PrazoDias = s.PrazoDias,
                ValorEstimado = s.ValorEstimado,
                TaxaAnualPercent = produto.TaxaAnualPercent
            }).ToList();
        }
    }
}
