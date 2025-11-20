using System.Collections.Concurrent;
using System.Diagnostics;
using InvestCAIXA.DTOs;
using InvestCAIXA.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace InvestCAIXA.Application.Services
{
    /// <summary>
    /// Serviço responsável por coletar e gerenciar dados de telemetria
    /// Armazena volumes de requisições e tempos de resposta para cada serviço
    /// Usa um dicionário estático para persistir métricas durante toda a execução
    /// </summary>
    public class TelemetriaService
    {
        // Dicionário thread-safe para armazenar métricas por serviço
        // ConcurrentDictionary permite acesso simultâneo de múltiplas threads
        // Static garante que os dados persistam entre diferentes instâncias do serviço
        private static readonly ConcurrentDictionary<string, MetricasServico> _metricas = new();

        private readonly IServiceProvider _serviceProvider;

        public TelemetriaService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Registra uma nova requisição para um serviço específico
        /// </summary>
        /// <param name="nomeServico">Nome do serviço (ex: "Simulacoes")</param>
        /// <param name="tempoRespostaMs">Tempo de resposta em milissegundos</param>
        public void RegistrarRequisicao(string nomeServico, double tempoRespostaMs)
        {
            // GetOrAdd: obtém a métrica existente ou cria uma nova se não existir
            var metricas = _metricas.GetOrAdd(nomeServico, _ => new MetricasServico());

            // Usa lock para garantir que apenas uma thread atualize por vez
            lock (metricas)
            {
                metricas.TotalRequisicoes++;
                metricas.SomaTempos += tempoRespostaMs;
                metricas.UltimaRequisicao = DateTime.UtcNow;

                // Atualiza tempo mínimo
                if (metricas.TempoMinimo == 0 || tempoRespostaMs < metricas.TempoMinimo)
                {
                    metricas.TempoMinimo = tempoRespostaMs;
                }

                // Atualiza tempo máximo
                if (tempoRespostaMs > metricas.TempoMaximo)
                {
                    metricas.TempoMaximo = tempoRespostaMs;
                }
            }
        }

        /// <summary>
        /// Obtém todos os dados de telemetria da API
        /// </summary>
        public async Task<TelemetriaResponseDto> ObterTelemetriaAsync()
        {
            // Converte as métricas coletadas em DTOs
            var servicosDto = _metricas.Select(kvp => new TelemetriaDto
            {
                Servico = kvp.Key,
                TotalRequisicoes = kvp.Value.TotalRequisicoes,
                TempoMedioMs = kvp.Value.TotalRequisicoes > 0 
                    ? Math.Round(kvp.Value.SomaTempos / kvp.Value.TotalRequisicoes, 2) 
                    : 0,
                TempoMinimoMs = Math.Round(kvp.Value.TempoMinimo, 2),
                TempoMaximoMs = Math.Round(kvp.Value.TempoMaximo, 2),
                UltimaRequisicao = kvp.Value.UltimaRequisicao
            }).OrderBy(s => s.Servico).ToList();

            // Calcula totais gerais
            var totalRequisicoesGeral = servicosDto.Sum(s => s.TotalRequisicoes);
            var tempoMedioGeral = servicosDto.Any() 
                ? Math.Round(servicosDto.Average(s => s.TempoMedioMs), 2) 
                : 0;

            // Cria um scope para obter o DbContext (necessário porque este serviço é Singleton)
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // Obtém volumes do banco de dados
            var volumes = new VolumesDadosDto
            {
                TotalClientes = await db.Clientes.CountAsync(),
                TotalSimulacoes = await db.Simulacoes.CountAsync(),
                TotalProdutos = await db.ProdutosInvestimento.CountAsync(),
                TotalPerfis = await db.PerfisRisco.CountAsync()
            };

            return new TelemetriaResponseDto
            {
                Servicos = servicosDto,
                TotalRequisicoesGeral = totalRequisicoesGeral,
                TempoMedioGeralMs = tempoMedioGeral,
                Volumes = volumes
            };
        }

        /// <summary>
        /// Limpa todas as métricas coletadas (útil para testes)
        /// </summary>
        public void LimparMetricas()
        {
            _metricas.Clear();
        }
    }

    /// <summary>
    /// Classe interna para armazenar métricas de um serviço
    /// </summary>
    internal class MetricasServico
    {
        public int TotalRequisicoes { get; set; }
        public double SomaTempos { get; set; }
        public double TempoMinimo { get; set; }
        public double TempoMaximo { get; set; }
        public DateTime? UltimaRequisicao { get; set; }
    }
}
