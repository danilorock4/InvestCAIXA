namespace InvestCAIXA.Domain.Entities
{
    public class Cliente
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public DateTime DataNascimento { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string SenhaHash { get; set; } = string.Empty; // Armazenará a senha em hash
        public int? PerfilRiscoId { get; set; } // Perfil de risco do cliente (nullable até responder questionário)
        public PerfilRisco? PerfilRisco { get; set; } // Relacionamento com PerfilRisco
    }
}
