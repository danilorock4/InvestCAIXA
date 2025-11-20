using InvestCAIXA.Domain.Entities;
using InvestCAIXA.Domain.Interfaces;
using InvestCAIXA.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace InvestCAIXA.Infrastructure.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AppDbContext _context;

        public ProdutoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProdutoInvestimento>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.ProdutosInvestimento.ToListAsync(cancellationToken);
        }

        public async Task<ProdutoInvestimento?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.ProdutosInvestimento.FindAsync(new object[] { id }, cancellationToken);
        }
    }
}