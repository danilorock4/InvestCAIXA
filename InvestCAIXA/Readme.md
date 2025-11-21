# InvestCAIXA - API de Simulação de Investimentos

API REST desenvolvida em .NET 8 para simulação de investimentos com recomendação de produtos baseada em perfil de risco do investidor.

## 🚀 Tecnologias

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8
- SQL Server 2022
- JWT Authentication
- Docker & Docker Compose
- xUnit, Moq, FluentAssertions
- Scalar (OpenAPI)

## 📋 Funcionalidades

- ✅ Autenticação JWT com registro e login
- ✅ Questionário de perfil de investidor (4 perguntas)
- ✅ Motor de recomendação por perfil de risco
- ✅ Simulação de investimentos com cálculo de rentabilidade
- ✅ Histórico de simulações por usuário
- ✅ Consulta de simulações por produto e data
- ✅ Telemetria com volumes e tempos de resposta
- ✅ Documentação interativa (Scalar UI)

## 🎯 Produtos de Investimento

1. **Poupança** (7% a.a.) - Perfil Conservador
2. **Fundos Variáveis** (13% a.a.) - Perfil Moderado
3. **Fundo de Ações** (20% a.a.) - Perfil Arrojado

## 🐳 Execução via Docker

Consulte o arquivo [DOCKER-SETUP.md](../DOCKER-SETUP.md) para instruções completas de execução via container.

**Quick start:**
```bash
docker-compose up -d
```

Acesse: http://localhost:5256/scalar/v1

### 🔌 Conectando ao Banco de Dados

Se você usa Azure Data Studio ou SSMS, consulte [CONECTAR-BANCO.md](../CONECTAR-BANCO.md) para instruções de como se conectar ao SQL Server do Docker e visualizar os dados.

## 📐 Arquitetura

Projeto estruturado em camadas seguindo princípios SOLID:

```
├── Domain/          # Entidades e interfaces de repositório
├── Application/     # Serviços e lógica de negócio
├── Infrastructure/  # Repositórios, DbContext e Migrations
├── Controllers/     # Endpoints da API
└── DTOs/           # Objetos de transferência de dados
```

## 🔐 Autenticação

JWT com PBKDF2 password hashing (100.000 iterações).

**Endpoints públicos:**
- `POST /api/auth/register` - Cadastro
- `POST /api/auth/login` - Login

**Endpoints protegidos:** Requerem header `Authorization: Bearer {token}`

## 📊 Endpoints Principais

- `POST /api/simulacoes` - Criar simulação
- `GET /api/simulacoes/minhas-simulacoes` - Histórico do usuário
- `GET /api/simulacoes/produto/{id}/dia` - Simulações por produto/data
- `POST /api/perfil/questionario` - Definir perfil de risco
- `GET /api/produtos` - Listar produtos
- `GET /api/produtos/recomendados/{perfilId}` - Produtos por perfil
- `GET /api/telemetria` - Métricas de uso

## 📚 Documentação

Documentação interativa disponível em: `/scalar/v1`

OpenAPI JSON estático: `/openapi/v1.json`

## 🧪 Testes

Projeto inclui **10 testes unitários e de integração** com xUnit, Moq e FluentAssertions:

### Testes Unitários (SimulacaoService)
- ✅ Criação de simulação com perfil conservador
- ✅ Validação de cliente inexistente
- ✅ Validação de cliente sem perfil de risco
- ✅ Validação de montante mínimo
- ✅ Cálculo correto para diferentes perfis (Conservador, Moderado, Arrojado)

### Testes de Integração
- ✅ Registro de cliente e geração de token JWT
- ✅ Resposta ao questionário e definição de perfil
- ✅ Criação de simulação completa
- ✅ Autenticação obrigatória (teste 401)
- ✅ Obtenção de telemetria

**Executar testes:**
```bash
dotnet test
```

**Resultado:** 10 de 10 testes passando ✅

## 👨‍💻 Autor

Desenvolvido para o desafio técnico PSI - Processo Seletivo Caixa Econômica Federal  
            


