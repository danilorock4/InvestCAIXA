namespace InvestCAIXA.Domain.Entities
{
    public class PerfilRisco
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public int PontuacaoMin { get; set; }
        public int PontuacaoMax { get; set; }
    }
}
