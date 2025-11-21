# 🐳 Guia de Execução com Docker

Este guia explica como executar o projeto InvestCAIXA usando Docker e Docker Compose.

## ⚠️ IMPORTANTE: SQL Server do Docker vs SQL Server Local

Este projeto usa um **SQL Server isolado no container Docker**. Se você tem um SQL Server instalado localmente na sua máquina (ex: ACERLU, DESKTOP-XXX, etc), são bancos de dados **DIFERENTES**:

- ✅ **SQL Server do Docker** (usado pela API): `localhost,1433`
- ❌ **SQL Server Local** (sua máquina): NÃO é usado pela API

**Regra de Ouro**: Para ver os dados da API, conecte-se ao `localhost,1433` com usuário `sa` e senha `InvestC@ixa2024!`

## 📋 Pré-requisitos

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) instalado
- [Docker Compose](https://docs.docker.com/compose/install/) (já incluído no Docker Desktop)
- Pelo menos 4GB de RAM disponível
- Portas 5256 (API) e 1433 (SQL Server) livres

## 🚀 Como Executar

### 1. Via Docker Compose (Recomendado)

Este método inicia automaticamente o SQL Server e a API.

```bash
# Na pasta raiz do projeto (onde está o docker-compose.yml)
cd c:\Users\lucia\Desktop\PSI_Desafio\InvestCAIXA

# Inicia todos os serviços em background
docker-compose up -d

# Acompanha os logs
docker-compose logs -f

# Verifica o status dos containers
docker-compose ps
```

**Aguarde aproximadamente 30-60 segundos** para o SQL Server inicializar e a API aplicar as migrations.

> ℹ️ **Sobre Persistência de Dados:**  
> Os dados do banco (clientes, simulações, etc.) são salvos em um volume Docker e **NÃO são perdidos** quando você para os containers com `docker-compose down`.  
> Apenas se você usar `docker-compose down -v` os dados serão apagados.

### 2. Acessando a API

Após os containers subirem:

- **API**: http://localhost:5256
- **Documentação Scalar**: http://localhost:5256/scalar/v1
- **SQL Server**: localhost:1433 (use SQL Server Management Studio ou Azure Data Studio)

### 3. Credenciais do Banco de Dados

⚠️ **IMPORTANTE**: A API usa o SQL Server no **container Docker**, não um SQL Server local instalado na sua máquina!

**Credenciais para conectar ao SQL Server do Docker:**
- **Server**: `localhost,1433` ou `127.0.0.1,1433`
- **Usuário**: `sa`
- **Senha**: `InvestC@ixa2024!`
- **Database**: `InvestCAIXA`
- **Trust Server Certificate**: `True` (marque essa opção)

### 4. Como Conectar sua Ferramenta SQL ao Docker

Para visualizar os dados no seu cliente SQL (SSMS, DBeaver, DataGrip, etc):

**Configuração da Conexão:**
- **Server/Host**: `localhost,1433` ou `127.0.0.1,1433`
- **Authentication**: SQL Server Authentication / SQL Login
- **Username/Login**: `sa`
- **Password**: `InvestC@ixa2024!`
- **Database**: `InvestCAIXA`
- **Trust Server Certificate**: `True` / `Yes` ⚠️ (Obrigatório!)

**Passos Gerais:**
1. Abra sua ferramenta SQL
2. Crie uma nova conexão
3. Use as credenciais acima
4. **Importante**: Habilite "Trust Server Certificate"
5. Teste a conexão
6. Salve como "InvestCAIXA Docker"

> 📚 **Guia Detalhado**: Para instruções passo a passo específicas para cada ferramenta, consulte o arquivo [CONECTAR-BANCO.md](./CONECTAR-BANCO.md)

## 🔧 Comandos Úteis

### ⚠️ IMPORTANTE: Persistência de Dados

Os dados do SQL Server são salvos em um **volume Docker persistente** (`sqlserver_data`). Isso significa que:

✅ **PERSISTE os dados** (recomendado para desenvolvimento):
```bash
# Para os containers mas MANTÉM os dados
docker-compose stop

# Para reiniciar depois
docker-compose start
```

✅ **PERSISTE os dados** (remove containers mas mantém volume):
```bash
# Remove os containers mas MANTÉM os dados do banco
docker-compose down

# Ao fazer docker-compose up -d novamente, seus dados ainda estarão lá
docker-compose up -d
```

❌ **APAGA TODOS OS DADOS** (use apenas quando quiser resetar tudo):
```bash
# Remove containers E volumes (perde todos os clientes, simulações, etc)
docker-compose down -v
```

### Parar os containers (mantém dados)
```bash
# Opção 1: Apenas para os containers
docker-compose stop

# Opção 2: Remove containers mas mantém o volume com os dados
docker-compose down
```

### Parar e REMOVER os dados (limpa o banco)
```bash
# ⚠️ CUIDADO: Isso apaga TODOS os dados do banco!
docker-compose down -v
```

### Reiniciar apenas a API (após mudanças no código)
```bash
# Rebuild da imagem
docker-compose build api

# Reinicia o serviço
docker-compose up -d api
```

### Ver logs de um serviço específico
```bash
# Logs da API
docker-compose logs -f api

# Logs do SQL Server
docker-compose logs -f sqlserver
```

### Entrar no container da API
```bash
docker exec -it investcaixa-api /bin/bash
```

### Verificar saúde dos containers
```bash
docker ps
# Procure pela coluna STATUS - deve mostrar "healthy"
```

### Gerenciar volumes (dados do banco)
```bash
# Listar volumes
docker volume ls

# Ver detalhes do volume do SQL Server
docker volume inspect investcaixa_sqlserver_data

# Fazer backup do volume (opcional, mas recomendado)
docker run --rm -v investcaixa_sqlserver_data:/data -v ${PWD}:/backup ubuntu tar czf /backup/sqlserver-backup.tar.gz /data

# Restaurar backup (se necessário)
docker run --rm -v investcaixa_sqlserver_data:/data -v ${PWD}:/backup ubuntu tar xzf /backup/sqlserver-backup.tar.gz -C /
```

## 🗄️ Migrations

As migrations são aplicadas **automaticamente** quando a API inicia. O Entity Framework Core detecta se o banco existe e cria/atualiza as tabelas conforme necessário.

Se precisar aplicar manualmente:

```bash
# Entra no container da API
docker exec -it investcaixa-api /bin/bash

# Aplica migrations
dotnet ef database update
```

## 🧪 Testando a API

### 1. Via Scalar UI (Mais fácil)
Abra http://localhost:5256/scalar/v1 no navegador

### 2. Via cURL

```bash
# Registrar novo cliente
curl -X POST http://localhost:5256/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "nome": "João Silva",
    "email": "joao@email.com",
    "senha": "Senha123!",
    "telefone": "11999999999",
    "dataNascimento": "1990-01-01"
  }'

# Login
curl -X POST http://localhost:5256/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "joao@email.com",
    "senha": "Senha123!"
  }'

# Obter telemetria (não requer autenticação)
curl http://localhost:5256/api/telemetria
```

## 🐛 Troubleshooting

### Problema: API não inicia
**Solução**: Verifique se o SQL Server está healthy
```bash
docker-compose logs sqlserver
docker inspect investcaixa-sqlserver --format='{{.State.Health.Status}}'
```

### Problema: "Login failed for user 'sa'"
**Solução**: O SQL Server ainda está inicializando. Aguarde mais 20-30 segundos.

### Problema: Porta 1433 ou 5256 já em uso
**Solução**: Pare outros serviços usando essas portas ou altere as portas no `docker-compose.yml`:
```yaml
ports:
  - "5257:8080"  # Usa porta 5257 no host ao invés de 5256
```

### Problema: "Cannot connect to the Docker daemon"
**Solução**: Certifique-se de que o Docker Desktop está rodando.

### Problema: Container sempre reiniciando
**Solução**: Veja os logs para identificar o erro
```bash
docker-compose logs api
```

### Problema: Clientes não aparecem na minha ferramenta SQL
**Causa**: Você está conectado ao SQL Server **local da sua máquina**, não ao SQL Server do **Docker**.

**Solução**: 
1. Verifique se está conectado a `localhost,1433` (SQL Server do Docker)
2. Se estiver conectado a outro servidor (ex: `ACERLU`, `DESKTOP-XXX`, `.\SQLEXPRESS`, etc), você está no banco errado
3. Crie uma **nova conexão** seguindo as instruções da seção "Como Conectar sua Ferramenta SQL ao Docker"
4. Os dados cadastrados pela API Docker **só existem** no banco do Docker
5. Consulte [CONECTAR-BANCO.md](./CONECTAR-BANCO.md) para guia detalhado

**Como verificar qual banco tem os dados da API:**
```powershell
# Conectar ao SQL Server do Docker via terminal
docker exec -it investcaixa-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "InvestC@ixa2024!" -C -Q "USE InvestCAIXA; SELECT * FROM Clientes;"
```

## 📦 Build Manual (Sem Docker Compose)

Se preferir construir e executar manualmente:

```bash
# 1. Inicia SQL Server
docker run -d \
  --name investcaixa-sqlserver \
  -e "ACCEPT_EULA=Y" \
  -e "SA_PASSWORD=InvestC@ixa2024!" \
  -p 1433:1433 \
  mcr.microsoft.com/mssql/server:2022-latest

# 2. Build da API
cd InvestCAIXA
docker build -t investcaixa-api .

# 3. Executa a API
docker run -d \
  --name investcaixa-api \
  -p 5256:8080 \
  -e "ConnectionStrings__DefaultConnection=Server=host.docker.internal;Database=InvestCAIXA;User Id=sa;Password=InvestC@ixa2024!;TrustServerCertificate=True" \
  investcaixa-api
```

## 🧹 Limpeza Completa

Para remover tudo (containers, imagens, volumes):

```bash
# Para e remove containers
docker-compose down -v

# Remove imagens
docker rmi investcaixa-api
docker rmi mcr.microsoft.com/mssql/server:2022-latest

# Remove volumes órfãos
docker volume prune
```

## 📝 Notas Importantes

1. **Senha em Produção**: Altere a senha do SQL Server (`SA_PASSWORD`) para algo mais seguro
2. **Secret Key JWT**: Altere a `JwtSettings__SecretKey` para uma chave única
3. **HTTPS**: Para produção, configure certificados SSL/TLS
4. **Recursos**: O SQL Server pode consumir bastante memória. Ajuste os limites se necessário:
```yaml
services:
  sqlserver:
    deploy:
      resources:
        limits:
          memory: 2G
```

## 🎯 Checklist de Sucesso

- [ ] Docker Desktop está rodando
- [ ] Portas 5256 e 1433 estão livres
- [ ] `docker-compose up -d` executou sem erros
- [ ] `docker-compose ps` mostra containers "healthy"
- [ ] http://localhost:5256/api/telemetria retorna JSON
- [ ] http://localhost:5256/scalar/v1 abre a documentação

## 📞 Suporte

Se encontrar problemas, verifique:
1. Logs dos containers: `docker-compose logs`
2. Status de saúde: `docker-compose ps`
3. Conectividade: `docker network inspect investcaixa_investcaixa-network`
