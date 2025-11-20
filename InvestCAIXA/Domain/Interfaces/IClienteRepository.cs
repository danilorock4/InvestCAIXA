using InvestCAIXA.Domain.Entities;

namespace InvestCAIXA.Domain.Interfaces
{
    public interface IClienteRepository
    {
        Task<Cliente?> GetByEmailAsync(string email);
        Task<Cliente?> GetByIdAsync(Guid id);
        Task<Cliente> CreateAsync(Cliente cliente);
        Task<bool> EmailExistsAsync(string email);
        Task UpdatePerfilRiscoAsync(Guid clienteId, int perfilRiscoId);
    }
}
