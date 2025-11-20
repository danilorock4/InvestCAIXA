using InvestCAIXA.Domain.Entities;

namespace InvestCAIXA.Domain.Interfaces
{
    public interface IProdutoRepository
    {
        Task<IEnumerable<ProdutoInvestimento>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ProdutoInvestimento?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    }
}