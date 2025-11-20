namespace InvestCAIXA.DTOs
{
    /// <summary>
    /// DTO que representa dados de telemetria de um serviço
    /// Contém volumes (quantidade de chamadas) e tempos de resposta
    /// </summary>
    public class TelemetriaDto
    {
        /// <summary>
        /// Nome do serviço (ex: "Simulacoes", "Autenticacao", "Produtos")
        /// </summary>
        public string Servico { get; set; } = string.Empty;

        /// <summary>
        /// Quantidade total de requisições feitas para este serviço
        /// </summary>
        public int TotalRequisicoes { get; set; }

        /// <summary>
        /// Tempo médio de resposta em milissegundos
        /// </summary>
        public double TempoMedioMs { get; set; }

        /// <summary>
        /// Tempo mínimo de resposta em milissegundos
        /// </summary>
        public double TempoMinimoMs { get; set; }

        /// <summary>
        /// Tempo máximo de resposta em milissegundos
        /// </summary>
        public double TempoMaximoMs { get; set; }

        /// <summary>
        /// Data/hora da última requisição para este serviço
        /// </summary>
        public DateTime? UltimaRequisicao { get; set; }
    }

    /// <summary>
    /// DTO que agrupa todos os dados de telemetria da API
    /// </summary>
    public class TelemetriaResponseDto
    {
        /// <summary>
        /// Lista de telemetria por serviço
        /// </summary>
        public List<TelemetriaDto> Servicos { get; set; } = new();

        /// <summary>
        /// Total geral de requisições na API
        /// </summary>
        public int TotalRequisicoesGeral { get; set; }

        /// <summary>
        /// Tempo médio geral de resposta em milissegundos
        /// </summary>
        public double TempoMedioGeralMs { get; set; }

        /// <summary>
        /// Volumes de dados armazenados no banco
        /// </summary>
        public VolumesDadosDto Volumes { get; set; } = new();
    }

    /// <summary>
    /// DTO que representa volumes de dados no banco
    /// </summary>
    public class VolumesDadosDto
    {
        public int TotalClientes { get; set; }
        public int TotalSimulacoes { get; set; }
        public int TotalProdutos { get; set; }
        public int TotalPerfis { get; set; }
    }
}
