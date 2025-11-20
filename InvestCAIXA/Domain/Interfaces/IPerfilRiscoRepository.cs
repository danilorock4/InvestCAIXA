using InvestCAIXA.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace InvestCAIXA.Domain.Interfaces
{
    public interface IPerfilRiscoRepository
    {
        Task<PerfilRisco?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<PerfilRisco>> GetAllAsync(CancellationToken cancellationToken = default);
        // Adicione outros métodos conforme sua necessidade
    }
}
