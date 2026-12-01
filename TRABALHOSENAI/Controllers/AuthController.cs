using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Chapter.WebApi.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioRepository _repository;
        private readonly IConfiguration _config;

        public AuthController(IUsuarioRepository repository, IConfiguration config)
        {
            _repository = repository;
            _config = config;
        }

        /// <summary>Realiza o login e devolve um token JWT.</summary>
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult Login(Usuario login)
        {
            Usuario usuario = _repository.BuscarPorEmail(login.Email);

            if (usuario == null || !SenhaValida(login.Senha, usuario.Senha))
                return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
                new Claim(JwtRegisteredClaimNames.Jti, usuario.Id.ToString())
            };

            var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: credenciais);

            return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
        }

        /// <summary>Cadastra um usuário (a senha é armazenada com hash).</summary>
        [HttpPost("registrar")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult Registrar(Usuario novo)
        {
            if (_repository.BuscarPorEmail(novo.Email) != null)
                return Conflict(new { mensagem = "E-mail já cadastrado." });

            novo.Senha = BCrypt.Net.BCrypt.HashPassword(novo.Senha);
            _repository.Cadastrar(novo);

            return StatusCode(StatusCodes.Status201Created, new { mensagem = "Usuário cadastrado." });
        }

        // Aceita hash BCrypt e, por compatibilidade com o db.sql, senhas antigas em texto puro.
        private static bool SenhaValida(string informada, string armazenada)
        {
            if (armazenada.StartsWith("$2"))
                return BCrypt.Net.BCrypt.Verify(informada, armazenada);

            return informada == armazenada;
        }
    }
}
