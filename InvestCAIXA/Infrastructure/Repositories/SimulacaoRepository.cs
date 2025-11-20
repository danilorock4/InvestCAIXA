using InvestCAIXA.Domain.Entities;
using InvestCAIXA.Domain.Interfaces;
using InvestCAIXA.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace InvestCAIXA.Infrastructure.Repositories
{
    public class SimulacaoRepository : ISimulacaoRepository
    {
        private readonly AppDbContext _context;

        public SimulacaoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Simulacao simulacao, CancellationToken cancellationToken = default)
        {
            _context.Simulacoes.Add(simulacao);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Simulacao>> GetByUsuarioAsync(int usuarioId, CancellationToken cancellationToken = default)
        {
            return await _context.Simulacoes
                .Where(s => s.UsuarioId == usuarioId)
                .OrderByDescending(s => s.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Simulacao>> GetByClienteAsync(Guid clienteId, CancellationToken cancellationToken = default)
        {
            return await _context.Simulacoes
                .Where(s => s.ClienteId == clienteId)
                .OrderByDescending(s => s.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Simulacao>> GetByProdutoEDiaAsync(int produtoId, DateTime data, CancellationToken cancellationToken = default)
        {
            // Normaliza a data para comparar apenas dia/mês/ano (ignora hora)
            var dataInicio = data.Date;
            var dataFim = dataInicio.AddDays(1);

            return await _context.Simulacoes
                .Where(s => s.ProdutoId == produtoId && s.CriadoEm >= dataInicio && s.CriadoEm < dataFim)
                .OrderBy(s => s.CriadoEm)
                .ToListAsync(cancellationToken);
        }
    }
}