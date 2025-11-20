
using InvestCAIXA.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InvestCAIXA.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Simulacao> Simulacoes { get; set; }
        public DbSet<ProdutoInvestimento> ProdutosInvestimento { get; set; }
        public DbSet<PerfilRisco> PerfisRisco { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProdutoInvestimento>().HasData(
                new ProdutoInvestimento { Id = 1, Nome = "Poupança", TaxaAnualPercent = 7.0m, MontanteMinimo = 100, PrazoMinimoDias = 1, PrazoMaximoDias = 3650, PreferLiquidez = true },
                new ProdutoInvestimento { Id = 2, Nome = "Fundos Variáveis", TaxaAnualPercent = 13.0m, MontanteMinimo = 500, PrazoMinimoDias = 30, PrazoMaximoDias = 3650, PreferLiquidez = false },
                new ProdutoInvestimento { Id = 3, Nome = "Fundo de Ações", TaxaAnualPercent = 20.0m, MontanteMinimo = 1000, PrazoMinimoDias = 90, PrazoMaximoDias = 3650, PreferLiquidez = false }
            );

            modelBuilder.Entity<PerfilRisco>().HasData(
                new PerfilRisco { Id = 1, Nome = "Conservador", Descricao = "Prioriza segurança e liquidez.", PontuacaoMin = 5, PontuacaoMax = 9 },
                new PerfilRisco { Id = 2, Nome = "Moderado", Descricao = "Busca equilíbrio entre risco e retorno.", PontuacaoMin = 10, PontuacaoMax = 17 },
                new PerfilRisco { Id = 3, Nome = "Arrojado", Descricao = "Aceita alta volatilidade para buscar maiores ganhos.", PontuacaoMin = 18, PontuacaoMax = 25 }
            );
        }
    }
}
