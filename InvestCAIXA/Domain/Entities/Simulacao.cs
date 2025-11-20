namespace InvestCAIXA.Domain.Entities
{
    public class Simulacao
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; } // Mantido para compatibilidade
        public Guid ClienteId { get; set; } // Campo correto para relacionamento
        public int ProdutoId { get; set; }
        public decimal Montante { get; set; }
        public int PrazoDias { get; set; }
        public decimal ValorEstimado { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    }
}