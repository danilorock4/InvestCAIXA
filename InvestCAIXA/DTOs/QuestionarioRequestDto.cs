using System.ComponentModel.DataAnnotations;

namespace InvestCAIXA.DTOs
{
    public class QuestionarioRequestDto
    {

        /// <summary>
        /// Qual é o seu objetivo principal ao investir?
        /// 1 = Preservar capital (2 pontos)
        /// 2 = Crescimento moderado (5 pontos)
        /// 3 = Máximo crescimento (8 pontos)
        /// </summary>
        [Required]
        [Range(1, 3, ErrorMessage = "Resposta deve ser entre 1 e 3")]
        public int Pergunta1 { get; set; }

        /// <summary>
        /// Por quanto tempo pretende manter o investimento?
        /// 1 = Menos de 1 ano (2 pontos)
        /// 2 = 1 a 3 anos (5 pontos)
        /// 3 = Mais de 3 anos (8 pontos)
        /// </summary>
        [Required]
        [Range(1, 3, ErrorMessage = "Resposta deve ser entre 1 e 3")]
        public int Pergunta2 { get; set; }

        /// <summary>
        /// Como você reagiria se seu investimento perdesse 20% do valor em um mês?
        /// 1 = Venderia tudo imediatamente (2 pontos)
        /// 2 = Aguardaria recuperação (5 pontos)
        /// 3 = Investiria mais aproveitando a queda (8 pontos)
        /// </summary>
        [Required]
        [Range(1, 3, ErrorMessage = "Resposta deve ser entre 1 e 3")]
        public int Pergunta3 { get; set; }

        /// <summary>
        /// Qual é a sua prioridade?
        /// 1 = Liquidez (poder retirar a qualquer momento) (1 ponto)
        /// 2 = Equilíbrio entre liquidez e rentabilidade (4 pontos)
        /// 3 = Máxima rentabilidade (7 pontos)
        /// </summary>
        [Required]
        [Range(1, 3, ErrorMessage = "Resposta deve ser entre 1 e 3")]
        public int Pergunta4 { get; set; }
    }

    public class QuestionarioResponseDto
    {
        public Guid ClienteId { get; set; }
        public int PontuacaoTotal { get; set; }
        public int PerfilRiscoId { get; set; }
        public string PerfilNome { get; set; } = string.Empty;
        public string PerfilDescricao { get; set; } = string.Empty;
    }
}
