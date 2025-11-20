using InvestCAIXA.Application.DTOs;

namespace InvestCAIXA.Application.Interfaces
{
    public interface ISimulacaoService
    {
        /// <summary>
        /// Simula um investimento para um cliente específico
        /// </summary>
        /// <param name="request">Dados da simulação (montante, prazo, preferências)</param>
        /// <param name="clienteId">ID do cliente autenticado</param>
        Task<SimulacaoResponseDto> SimularAsync(SimulacaoRequestDto request, Guid clienteId, CancellationToken cancellationToken = default);
        
        Task<IEnumerable<SimulacaoResponseDto>> HistoricoPorClienteAsync(Guid clienteId, CancellationToken cancellationToken = default);
        
        Task<IEnumerable<SimulacaoResponseDto>> SimulacoesPorProdutoEDiaAsync(int produtoId, DateTime data, CancellationToken cancellationToken = default);
    }
}