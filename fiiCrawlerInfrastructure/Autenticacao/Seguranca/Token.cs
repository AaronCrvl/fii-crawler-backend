using fiiCrawlerCore.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace fiiCrawlerInfrastructure.Autenticacao.Seguranca
{
    public class Token
    {
        private const int TamanhoMinimoDaChave = 32; // 256 bits, o mínimo para o HMAC-SHA256
        private readonly SymmetricSecurityKey chave;

        public Token(IConfiguration configuracao)
        {
            this.chave = LerChave(configuracao);
        }

        /// <summary>
        /// Lê a chave de assinatura da configuração (Jwt:Key).
        /// A chave não tem valor padrão: sem ela a api não inicia.
        /// </summary>
        public static SymmetricSecurityKey LerChave(IConfiguration configuracao)
        {
            var bytes = Encoding.UTF8.GetBytes(configuracao["Jwt:Key"] ?? "");
            if (bytes.Length < TamanhoMinimoDaChave)
                throw new InvalidOperationException(
                    $"Configure a chave 'Jwt:Key' (variável de ambiente Jwt__Key) com pelo menos {TamanhoMinimoDaChave} caracteres. Veja o README.");

            return new SymmetricSecurityKey(bytes);
        }

        public UserToken GenerateToken(Usuario usuario)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var expiracao = DateTime.UtcNow.AddHours(2);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.id.ToString()),
                    new Claim(ClaimTypes.Name, usuario.username),
                    new Claim(ClaimTypes.Role, usuario.categoria ?? "")
                }),
                Expires = expiracao,
                SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return new UserToken { Token = tokenHandler.WriteToken(token), Expiration = expiracao };
        }
    }
}
