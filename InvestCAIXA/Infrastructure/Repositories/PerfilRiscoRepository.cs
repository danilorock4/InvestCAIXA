using InvestCAIXA.Domain.Entities;
using InvestCAIXA.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace InvestCAIXA.Infrastructure.Repositories
{
    public class PerfilRiscoRepository : IPerfilRiscoRepository
    {
        private readonly AppDbContext _db;

        public PerfilRiscoRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<PerfilRisco?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _db.PerfisRisco.FindAsync(new object[] { id }, cancellationToken);
        }

        public async Task<IEnumerable<PerfilRisco>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _db.PerfisRisco.AsNoTracking().ToListAsync(cancellationToken);
        }
    }
}
