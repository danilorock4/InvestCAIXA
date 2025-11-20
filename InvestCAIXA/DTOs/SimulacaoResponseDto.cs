namespace InvestCAIXA.Application.DTOs
{
    public class SimulacaoResponseDto
    {
        public int ProdutoId { get; set; }
        public string ProdutoNome { get; set; } = string.Empty;
        public decimal MontanteInvestido { get; set; }
        public int PrazoDias { get; set; }
        public decimal ValorEstimado { get; set; }
        public decimal TaxaAnualPercent { get; set; }
    }
}