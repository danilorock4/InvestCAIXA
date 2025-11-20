using Xunit;
using Moq;
using FluentAssertions;
using InvestCAIXA.Application.Services;
using InvestCAIXA.Application.DTOs;
using InvestCAIXA.Domain.Entities;
using InvestCAIXA.Domain.Interfaces;

namespace InvestCAIXA.Tests.UnitTests
{
    /// <summary>
    /// Testes unitários para o SimulacaoService
    /// Testa a lógica de negócio de forma isolada usando Mocks
    /// </summary>
    public class SimulacaoServiceTests
    {
        private readonly Mock<IProdutoRepository> _produtoRepoMock;
        private readonly Mock<ISimulacaoRepository> _simRepoMock;
        private readonly Mock<IClienteRepository> _clienteRepoMock;
        private readonly SimulacaoService _service;

        public SimulacaoServiceTests()
        {
            // Arrange: Cria mocks dos repositórios
            _produtoRepoMock = new Mock<IProdutoRepository>();
            _simRepoMock = new Mock<ISimulacaoRepository>();
            _clienteRepoMock = new Mock<IClienteRepository>();
            
            // Cria a instância do serviço com os mocks
            _service = new SimulacaoService(
                _produtoRepoMock.Object,
                _simRepoMock.Object,
                _clienteRepoMock.Object
            );
        }

        [Fact(DisplayName = "Deve criar simulação com sucesso para cliente com perfil conservador")]
        public async Task SimularAsync_ClienteConservador_DeveCriarSimulacaoComSucesso()
        {
            // Arrange: Prepara os dados de teste
            var clienteId = Guid.NewGuid();
            var cliente = new Cliente
            {
                Id = clienteId,
                Nome = "João Silva",
                Email = "joao@email.com",
                PerfilRiscoId = 1 // Conservador
            };

            var produtos = new List<ProdutoInvestimento>
            {
                new ProdutoInvestimento
                {
                    Id = 1,
                    Nome = "Poupança",
                    TaxaAnualPercent = 7.0m,
                    MontanteMinimo = 100,
                    PrazoMinimoDias = 30,
                    PrazoMaximoDias = 3650
                }
            };

            var request = new SimulacaoRequestDto
            {
                Montante = 5000,
                PrazoDias = 365,
                PreferLiquidez = false
            };

            // Configura os mocks para retornar dados esperados
            _clienteRepoMock.Setup(x => x.GetByIdAsync(clienteId))
                .ReturnsAsync(cliente);
            
            _produtoRepoMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(produtos);
            
            _simRepoMock.Setup(x => x.AddAsync(It.IsAny<Simulacao>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act: Executa o método a ser testado
            var resultado = await _service.SimularAsync(request, clienteId);

            // Assert: Verifica os resultados
            resultado.Should().NotBeNull();
            resultado.ProdutoId.Should().Be(1);
            resultado.ProdutoNome.Should().Be("Poupança");
            resultado.MontanteInvestido.Should().Be(5000);
            resultado.PrazoDias.Should().Be(365);
            resultado.TaxaAnualPercent.Should().Be(7.0m);
            resultado.ValorEstimado.Should().BeGreaterThan(5000); // Deve ter rendimento

            // Verifica que o repositório foi chamado corretamente
            _simRepoMock.Verify(x => x.AddAsync(
                It.Is<Simulacao>(s => 
                    s.ClienteId == clienteId && 
                    s.Montante == 5000 && 
                    s.PrazoDias == 365),
                It.IsAny<CancellationToken>()), 
                Times.Once);
        }

        [Fact(DisplayName = "Deve lançar exceção se cliente não existir")]
        public async Task SimularAsync_ClienteInexistente_DeveLancarExcecao()
        {
            // Arrange
            var clienteId = Guid.NewGuid();
            var request = new SimulacaoRequestDto
            {
                Montante = 5000,
                PrazoDias = 365
            };

            _clienteRepoMock.Setup(x => x.GetByIdAsync(clienteId))
                .ReturnsAsync((Cliente?)null);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.SimularAsync(request, clienteId)
            );
        }

        [Fact(DisplayName = "Deve lançar exceção se cliente não tem perfil de risco")]
        public async Task SimularAsync_ClienteSemPerfil_DeveLancarExcecao()
        {
            // Arrange
            var clienteId = Guid.NewGuid();
            var cliente = new Cliente
            {
                Id = clienteId,
                Nome = "Maria Silva",
                Email = "maria@email.com",
                PerfilRiscoId = null // Sem perfil
            };

            var request = new SimulacaoRequestDto
            {
                Montante = 5000,
                PrazoDias = 365
            };

            _clienteRepoMock.Setup(x => x.GetByIdAsync(clienteId))
                .ReturnsAsync(cliente);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.SimularAsync(request, clienteId)
            );

            exception.Message.Should().Contain("questionário de perfil");
        }

        [Fact(DisplayName = "Deve lançar exceção se montante for menor que o mínimo")]
        public async Task SimularAsync_MontanteMenorQueMinimo_DeveLancarExcecao()
        {
            // Arrange
            var clienteId = Guid.NewGuid();
            var cliente = new Cliente
            {
                Id = clienteId,
                Nome = "Pedro Silva",
                Email = "pedro@email.com",
                PerfilRiscoId = 1
            };

            var produtos = new List<ProdutoInvestimento>
            {
                new ProdutoInvestimento
                {
                    Id = 1,
                    Nome = "Poupança",
                    TaxaAnualPercent = 7.0m,
                    MontanteMinimo = 1000, // Mínimo 1000
                    PrazoMinimoDias = 30,
                    PrazoMaximoDias = 3650
                }
            };

            var request = new SimulacaoRequestDto
            {
                Montante = 500, // Menor que o mínimo
                PrazoDias = 365
            };

            _clienteRepoMock.Setup(x => x.GetByIdAsync(clienteId))
                .ReturnsAsync(cliente);
            
            _produtoRepoMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(produtos);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.SimularAsync(request, clienteId)
            );

            exception.Message.Should().Contain("Montante mínimo");
        }

        [Theory(DisplayName = "Deve calcular corretamente para diferentes perfis")]
        [InlineData(1, "Poupança", 7.0)]
        [InlineData(2, "Fundos Variáveis", 13.0)]
        [InlineData(3, "Fundo de Ações", 20.0)]
        public async Task SimularAsync_DiferentesPerfis_DeveEscolherProdutoCorreto(
            int perfilId, string nomeProdutoEsperado, decimal taxaEsperada)
        {
            // Arrange
            var clienteId = Guid.NewGuid();
            var cliente = new Cliente
            {
                Id = clienteId,
                Nome = "Teste",
                Email = "teste@email.com",
                PerfilRiscoId = perfilId
            };

            var produtos = new List<ProdutoInvestimento>
            {
                new ProdutoInvestimento { Id = 1, Nome = "Poupança", TaxaAnualPercent = 7.0m, 
                    MontanteMinimo = 100, PrazoMinimoDias = 1, PrazoMaximoDias = 3650 },
                new ProdutoInvestimento { Id = 2, Nome = "Fundos Variáveis", TaxaAnualPercent = 13.0m,
                    MontanteMinimo = 500, PrazoMinimoDias = 30, PrazoMaximoDias = 3650 },
                new ProdutoInvestimento { Id = 3, Nome = "Fundo de Ações", TaxaAnualPercent = 20.0m,
                    MontanteMinimo = 1000, PrazoMinimoDias = 180, PrazoMaximoDias = 3650 }
            };

            var request = new SimulacaoRequestDto
            {
                Montante = 5000,
                PrazoDias = 365
            };

            _clienteRepoMock.Setup(x => x.GetByIdAsync(clienteId))
                .ReturnsAsync(cliente);
            
            _produtoRepoMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(produtos);
            
            _simRepoMock.Setup(x => x.AddAsync(It.IsAny<Simulacao>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act
            var resultado = await _service.SimularAsync(request, clienteId);

            // Assert
            resultado.ProdutoNome.Should().Be(nomeProdutoEsperado);
            resultado.TaxaAnualPercent.Should().Be(taxaEsperada);
        }
    }
}
