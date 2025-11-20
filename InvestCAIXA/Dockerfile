# Stage 1: Build
# Usa a imagem oficial do .NET 8 SDK para compilar o projeto
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia o arquivo de projeto e restaura as dependências
# Isso é feito primeiro para aproveitar o cache do Docker
COPY ["InvestCAIXA.csproj", "./"]
RUN dotnet restore "InvestCAIXA.csproj"

# Copia todo o código-fonte
COPY . .

# Compila o projeto em modo Release
RUN dotnet build "InvestCAIXA.csproj" -c Release -o /app/build

# Stage 2: Publish
# Publica a aplicação (cria os arquivos finais otimizados)
FROM build AS publish
RUN dotnet publish "InvestCAIXA.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
# Usa a imagem menor do ASP.NET Runtime para executar a aplicação
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Expõe a porta 8080 (porta padrão do ASP.NET Core em containers)
EXPOSE 8080
EXPOSE 8081

# Copia os arquivos publicados do stage anterior
COPY --from=publish /app/publish .

# Define variáveis de ambiente
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Comando para iniciar a aplicação
ENTRYPOINT ["dotnet", "InvestCAIXA.dll"]
