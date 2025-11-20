using System.Diagnostics;
using InvestCAIXA.Application.Services;

namespace InvestCAIXA.Infrastructure
{
    /// <summary>
    /// Middleware que intercepta todas as requisições HTTP
    /// Mede o tempo de resposta e registra no serviço de telemetria
    /// </summary>
    public class TelemetriaMiddleware
    {
        private readonly RequestDelegate _next;

        public TelemetriaMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        /// <summary>
        /// Método invocado para cada requisição HTTP
        /// </summary>
        public async Task InvokeAsync(HttpContext context, TelemetriaService telemetriaService)
        {
            // Ignora requisições para o próprio endpoint de telemetria (evita loop)
            if (context.Request.Path.StartsWithSegments("/api/telemetria"))
            {
                await _next(context);
                return;
            }

            // Cria um cronômetro para medir o tempo
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // Chama o próximo middleware/controller
                await _next(context);
            }
            finally
            {
                // Para o cronômetro
                stopwatch.Stop();

                // Extrai o nome do serviço a partir do path
                // Ex: /api/simulacoes/minhas-simulacoes -> "Simulacoes"
                var nomeServico = ExtrairNomeServico(context.Request.Path);

                if (!string.IsNullOrEmpty(nomeServico))
                {
                    // Registra a métrica
                    telemetriaService.RegistrarRequisicao(nomeServico, stopwatch.Elapsed.TotalMilliseconds);
                }
            }
        }

        /// <summary>
        /// Extrai o nome do serviço a partir do path da requisição
        /// </summary>
        /// <param name="path">Path da requisição (ex: /api/simulacoes)</param>
        /// <returns>Nome do serviço (ex: "Simulacoes")</returns>
        private string ExtrairNomeServico(PathString path)
        {
            var segments = path.Value?.Split('/', StringSplitOptions.RemoveEmptyEntries);
            
            // Verifica se o path segue o padrão /api/{servico}
            if (segments != null && segments.Length >= 2 && segments[0].Equals("api", StringComparison.OrdinalIgnoreCase))
            {
                // Retorna o nome do serviço com primeira letra maiúscula
                var servico = segments[1];
                return char.ToUpper(servico[0]) + servico.Substring(1);
            }

            return string.Empty;
        }
    }

    /// <summary>
    /// Classe de extensão para facilitar o registro do middleware
    /// </summary>
    public static class TelemetriaMiddlewareExtensions
    {
        public static IApplicationBuilder UseTelemetria(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<TelemetriaMiddleware>();
        }
    }
}
