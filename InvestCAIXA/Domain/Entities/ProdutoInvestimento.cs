namespace InvestCAIXA.Domain.Entities
{
    public class ProdutoInvestimento
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal TaxaAnualPercent { get; set; } // ex: 5.5 = 5.5% a.a.
        public decimal MontanteMinimo { get; set; }
        public int PrazoMinimoDias { get; set; }
        public int PrazoMaximoDias { get; set; }
        public bool PreferLiquidez { get; set; }
    }
}