using InvestCAIXA.Domain.Entities;

namespace InvestCAIXA.Domain.Interfaces
{
    public interface ISimulacaoRepository
    {
        Task AddAsync(Simulacao simulacao, CancellationToken cancellationToken = default);
        Task<IEnumerable<Simulacao>> GetByUsuarioAsync(int usuarioId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Simulacao>> GetByClienteAsync(Guid clienteId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Simulacao>> GetByProdutoEDiaAsync(int produtoId, DateTime data, CancellationToken cancellationToken = default);
    }
}