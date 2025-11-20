using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using InvestCAIXA.Domain.Entities;
using InvestCAIXA.Domain.Interfaces;
using InvestCAIXA.DTOs;

namespace InvestCAIXA.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IClienteRepository _clienteRepository;

        public AuthController(IConfiguration configuration, IClienteRepository clienteRepository)
        {
            _configuration = configuration;
            _clienteRepository = clienteRepository;
        }

        /// <summary>
        /// Registrar novo cliente
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar se email já existe
            if (await _clienteRepository.EmailExistsAsync(request.Email))
            {
                return BadRequest(new { Message = "Email já cadastrado" });
            }

            // Criar novo cliente
            var cliente = new Cliente
            {
                Nome = request.Nome,
                Email = request.Email,
                DataNascimento = request.DataNascimento,
                Telefone = request.Telefone ?? string.Empty,
                SenhaHash = HashPassword(request.Senha)
            };

            await _clienteRepository.CreateAsync(cliente);

            // Gerar token automaticamente após registro
            var token = GenerateJwtToken(cliente.Id.ToString(), cliente.Email, cliente.Nome);

            return CreatedAtAction(nameof(Register), new
            {
                Message = "Cliente cadastrado com sucesso",
                ClienteId = cliente.Id,
                Token = token
            });
        }

        /// <summary>
        /// Login de cliente existente
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // Buscar cliente pelo email
            var cliente = await _clienteRepository.GetByEmailAsync(request.Email);

            if (cliente == null || !VerifyPassword(request.Senha, cliente.SenhaHash))
            {
                return Unauthorized(new { Message = "Credenciais inválidas" });
            }

            var token = GenerateJwtToken(cliente.Id.ToString(), cliente.Email, cliente.Nome);
            return Ok(new
            {
                Token = token,
                ClienteId = cliente.Id,
                Nome = cliente.Nome
            });
        }

        private string GenerateJwtToken(string clienteId, string email, string nome)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"];
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];
            var expirationMinutes = int.Parse(jwtSettings["ExpirationMinutes"] ?? "60");

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, clienteId),
                new Claim("ClienteId", clienteId),  // Claim adicional para facilitar acesso
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Name, nome),
                new Claim(JwtRegisteredClaimNames.Sub, email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // Hash de senha usando PBKDF2
        private string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(128 / 8);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                iterations: 100000,
                HashAlgorithmName.SHA256,
                256 / 8);

            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        // Verificar senha
        private bool VerifyPassword(string password, string hashedPassword)
        {
            try
            {
                var parts = hashedPassword.Split(':');
                if (parts.Length != 2) return false;

                byte[] salt = Convert.FromBase64String(parts[0]);
                byte[] storedHash = Convert.FromBase64String(parts[1]);

                byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                    Encoding.UTF8.GetBytes(password),
                    salt,
                    iterations: 100000,
                    HashAlgorithmName.SHA256,
                    256 / 8);

                return storedHash.SequenceEqual(hash);
            }
            catch
            {
                return false;
            }
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
    }
}
