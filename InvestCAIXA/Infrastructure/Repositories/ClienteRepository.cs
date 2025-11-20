using InvestCAIXA.Domain.Entities;
using InvestCAIXA.Domain.Interfaces;
using InvestCAIXA.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace InvestCAIXA.Infrastructure.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly AppDbContext _context;

        public ClienteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Cliente?> GetByEmailAsync(string email)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(c => c.Email == email);
        }

        public async Task<Cliente?> GetByIdAsync(Guid id)
        {
            return await _context.Clientes.FindAsync(id);
        }

        public async Task<Cliente> CreateAsync(Cliente cliente)
        {
            cliente.Id = Guid.NewGuid();
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Clientes
                .AnyAsync(c => c.Email == email);
        }

        public async Task UpdatePerfilRiscoAsync(Guid clienteId, int perfilRiscoId)
        {
            var cliente = await _context.Clientes.FindAsync(clienteId);
            if (cliente != null)
            {
                cliente.PerfilRiscoId = perfilRiscoId;
                _context.Clientes.Update(cliente);
                await _context.SaveChangesAsync();
            }
        }
    }
}
