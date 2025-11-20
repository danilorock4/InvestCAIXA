using System.ComponentModel.DataAnnotations;

namespace InvestCAIXA.Application.DTOs
{
    /// <summary>
    /// DTO para requisição de simulação de investimento
    /// O ClienteId é extraído automaticamente do token JWT
    /// </summary>
    public class SimulacaoRequestDto
    {
        // ClienteId não vem mais no body - é extraído do token JWT automaticamente
        
        [Required(ErrorMessage = "Montante é obrigatório")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Montante deve ser maior que zero")]
        public decimal Montante { get; set; }
        
        [Required(ErrorMessage = "Prazo é obrigatório")]
        [Range(1, int.MaxValue, ErrorMessage = "Prazo deve ser maior que zero")]
        public int PrazoDias { get; set; }
        
        public bool PreferLiquidez { get; set; } = false;
    }
}