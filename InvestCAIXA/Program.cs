using System.Reflection;
using System.IO;
using System.Text;
using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using InvestCAIXA.Infrastructure;
using InvestCAIXA.Application.Interfaces;
using InvestCAIXA.Application.Services;


var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
// Registra o contexto do EF Core usando SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));
// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddRazorPages();

// Configurar autenticação JWT
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

builder.Services.AddAuthorization();

// Registrar Application + Infrastructure
builder.Services.AddScoped<InvestCAIXA.Application.Interfaces.ISimulacaoService, InvestCAIXA.Application.Services.SimulacaoService>();
builder.Services.AddScoped<InvestCAIXA.Domain.Interfaces.IProdutoRepository, InvestCAIXA.Infrastructure.Repositories.ProdutoRepository>();
builder.Services.AddScoped<InvestCAIXA.Domain.Interfaces.ISimulacaoRepository, InvestCAIXA.Infrastructure.Repositories.SimulacaoRepository>();
builder.Services.AddScoped<InvestCAIXA.Domain.Interfaces.IPerfilRiscoRepository, InvestCAIXA.Infrastructure.Repositories.PerfilRiscoRepository>();
builder.Services.AddScoped<InvestCAIXA.Domain.Interfaces.IClienteRepository, InvestCAIXA.Infrastructure.Repositories.ClienteRepository>();

// Registrar serviço de telemetria como Singleton (uma única instância compartilhada)
// Singleton é importante para acumular métricas durante toda a execução da aplicação
builder.Services.AddSingleton<TelemetriaService>();

var app = builder.Build();

// Aplica migrations automaticamente ao iniciar (necessário para Docker)
// Isso cria o banco de dados e tabelas se não existirem
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        // Aplica migrations pendentes
        context.Database.Migrate();
        Console.WriteLine("✅ Database migrations aplicadas com sucesso!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Erro ao aplicar migrations: {ex.Message}");
        // Em produção, você pode querer lançar a exceção
        // throw;
    }
}

// Configure the HTTP request pipeline.
// Serve o documento OpenAPI estático primeiro
app.MapGet("/openapi/v1.json", async context =>
{
    var filePath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "openapi", "v1.json");
    context.Response.ContentType = "application/json";
    await context.Response.WriteAsync(await File.ReadAllTextAsync(filePath));
});

// Mapeia a UI do Scalar apontando para o documento OpenAPI
// Disponível em todos os ambientes para facilitar acesso no Docker
app.MapScalarApiReference(options =>
{
    options
        .WithTitle("InvestCAIXA API")
        .WithTheme(Scalar.AspNetCore.ScalarTheme.Purple)
        .WithDefaultHttpClient(Scalar.AspNetCore.ScalarTarget.CSharp, Scalar.AspNetCore.ScalarClient.HttpClient)
        .WithOpenApiRoutePattern("/openapi/v1.json");
});

app.UseHttpsRedirection();

// Serve arquivos estáticos (inclui o documento OpenAPI em wwwroot)
app.UseStaticFiles();

// Ativa o middleware de telemetria (deve vir antes de Authentication/Authorization)
// Isso garante que todas as requisições sejam medidas
app.UseTelemetria();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapRazorPages();

app.Run();

// Torna a classe Program acessível para testes de integração
public partial class Program { }
