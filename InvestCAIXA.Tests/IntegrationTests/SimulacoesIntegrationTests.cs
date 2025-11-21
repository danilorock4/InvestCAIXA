using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using InvestCAIXA.Infrastructure;
using InvestCAIXA.Application.DTOs;
using Xunit;

namespace InvestCAIXA.Tests.IntegrationTests
{
    /// <summary>
    /// Testes de integração para os endpoints de simulação
    /// Testa a API completa, incluindo autenticação, banco de dados e endpoints
    /// </summary>
    public class SimulacoesIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public SimulacoesIntegrationTests(WebApplicationFactory<Program> factory)
        {
            // Configura factory para usar banco em memória
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Remove o DbContext do SQL Server
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                    
                    if (descriptor != null)
                    {
                        services.Remove(descriptor);
                    }

                    // Adiciona DbContext em memória para testes
                    services.AddDbContext<AppDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("InvestCAIXA_Test");
                    });

                    // Garante que o banco está criado e com seed
                    var sp = services.BuildServiceProvider();
                    using var scope = sp.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    db.Database.EnsureCreated();
                });
            });

            _client = _factory.CreateClient();
        }

        [Fact(DisplayName = "Deve registrar cliente e retornar token JWT")]
        public async Task Register_NovoCliente_DeveRetornarToken()
        {
            // Arrange
            var registerDto = new
            {
                nome = "Cliente Teste",
                email = $"teste_{Guid.NewGuid()}@email.com",
                senha = "Senha123!",
                telefone = "11999999999",
                dataNascimento = "1990-01-01"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/auth/register", registerDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var content = await response.Content.ReadAsStringAsync();
            content.Should().Contain("token");
        }

        [Fact(DisplayName = "Deve responder questionário e definir perfil")]
        public async Task Questionario_RespostasConservadoras_DeveRetornarPerfilConservador()
        {
            // Arrange - Registrar e fazer login
            var email = $"conservador_{Guid.NewGuid()}@email.com";
            await RegistrarCliente(email);
            var token = await FazerLogin(email);

            _client.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", token);

            var questionarioDto = new
            {
                idade = 65,
                objetivoInvestimento = "preservar capital",
                toleranciaRisco = "baixa",
                prazoInvestimento = "curto prazo"
            };

            // Act
            var response = await _client.PostAsJsonAsync(
                "/api/perfil/questionario", 
                questionarioDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var resultado = await response.Content.ReadFromJsonAsync<JsonElement>();
            resultado.GetProperty("perfilNome").GetString().Should().Be("Conservador");
        }

        [Fact(DisplayName = "Deve criar simulação com sucesso após definir perfil")]
        public async Task CriarSimulacao_ClienteComPerfil_DeveCriarComSucesso()
        {
            // Arrange - Preparar cliente com perfil
            var email = $"simulacao_{Guid.NewGuid()}@email.com";
            await RegistrarCliente(email);
            var token = await FazerLogin(email);
            await DefinirPerfil(token, 2); // Perfil Moderado

            _client.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", token);

            var simulacaoDto = new
            {
                montante = 5000.00,
                prazoDias = 365,
                preferLiquidez = false
            };

            // Act
            var response = await _client.PostAsJsonAsync(
                "/api/simulacoes", 
                simulacaoDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            
            var resultado = await response.Content.ReadFromJsonAsync<SimulacaoResponseDto>();
            resultado.Should().NotBeNull();
            resultado!.ProdutoNome.Should().Be("Fundos Variáveis");
            resultado.MontanteInvestido.Should().Be(5000);
            resultado.ValorEstimado.Should().BeGreaterThan(5000);
        }

        [Fact(DisplayName = "Deve retornar erro 401 ao tentar simular sem autenticação")]
        public async Task CriarSimulacao_SemAutenticacao_DeveRetornar401()
        {
            // Arrange
            var simulacaoDto = new
            {
                montante = 5000.00,
                prazoDias = 365
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/simulacoes", simulacaoDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact(DisplayName = "Deve retornar histórico de simulações do cliente")]
        public async Task ObterMinhasSimulacoes_ClienteComSimulacoes_DeveRetornarLista()
        {
            // Arrange - Criar cliente e simulações
            var email = $"historico_{Guid.NewGuid()}@email.com";
            await RegistrarCliente(email);
            var token = await FazerLogin(email);
            await DefinirPerfil(token, 1);

            _client.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", token);

            // Criar 3 simulações
            for (int i = 0; i < 3; i++)
            {
                await _client.PostAsJsonAsync("/api/simulacoes", new
                {
                    montante = 1000 + (i * 1000),
                    prazoDias = 365
                });
            }

            // Act
            var response = await _client.GetAsync("/api/simulacoes/minhas-simulacoes");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var content = await response.Content.ReadAsStringAsync();
            var resultado = JsonSerializer.Deserialize<JsonElement>(content);
            
            var simulacoes = resultado.GetProperty("simulacoes");
            simulacoes.GetArrayLength().Should().BeGreaterThanOrEqualTo(3);
        }

        [Fact(DisplayName = "Deve obter telemetria com volumes e tempos")]
        public async Task ObterTelemetria_DeveRetornarMetricas()
        {
            // Arrange - Fazer algumas requisições para gerar métricas
            var email = $"telemetria_{Guid.NewGuid()}@email.com";
            await RegistrarCliente(email);
            await FazerLogin(email);

            // Act
            var response = await _client.GetAsync("/api/telemetria");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var telemetria = await response.Content.ReadFromJsonAsync<JsonElement>();
            
            telemetria.GetProperty("servicos").ValueKind.Should().Be(JsonValueKind.Array);
            telemetria.GetProperty("totalRequisicoesGeral").GetInt32().Should().BeGreaterThan(0);
            telemetria.GetProperty("volumes").ValueKind.Should().Be(JsonValueKind.Object);
        }

        // Métodos auxiliares para os testes
        private async Task<string> RegistrarCliente(string email)
        {
            var registerDto = new
            {
                nome = "Cliente Teste",
                email = email,
                senha = "Senha123!",
                telefone = "11999999999",
                dataNascimento = "1990-01-01"
            };

            var response = await _client.PostAsJsonAsync("/api/auth/register", registerDto);
            response.EnsureSuccessStatusCode();
            
            var content = await response.Content.ReadFromJsonAsync<JsonElement>();
            return content.GetProperty("token").GetString()!;
        }

        private async Task<string> FazerLogin(string email)
        {
            var loginDto = new
            {
                email = email,
                senha = "Senha123!"
            };

            var response = await _client.PostAsJsonAsync("/api/auth/login", loginDto);
            response.EnsureSuccessStatusCode();
            
            var content = await response.Content.ReadFromJsonAsync<JsonElement>();
            return content.GetProperty("token").GetString()!;
        }

        private async Task DefinirPerfil(string token, int perfilId)
        {
            _client.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", token);

            // Respostas que levam ao perfil desejado
            var questionarioDto = perfilId switch
            {
                1 => new { idade = 65, objetivoInvestimento = "preservar capital", 
                          toleranciaRisco = "baixa", prazoInvestimento = "curto prazo" },
                2 => new { idade = 45, objetivoInvestimento = "crescimento moderado", 
                          toleranciaRisco = "moderada", prazoInvestimento = "médio prazo" },
                3 => new { idade = 25, objetivoInvestimento = "crescimento agressivo", 
                          toleranciaRisco = "alta", prazoInvestimento = "longo prazo" },
                _ => throw new ArgumentException("Perfil inválido")
            };

            var response = await _client.PostAsJsonAsync("/api/perfil/questionario", questionarioDto);
            response.EnsureSuccessStatusCode();
        }
    }
}
