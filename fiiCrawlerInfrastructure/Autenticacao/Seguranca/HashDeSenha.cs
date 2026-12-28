using fiiCrawlerCore.Models;
using Microsoft.AspNetCore.Identity;
using System;

namespace fiiCrawlerInfrastructure.Autenticacao.Seguranca
{
    /// <summary>
    /// Gera e confere o hash das senhas com o PasswordHasher do ASP.NET Core (PBKDF2 com salt).
    /// A senha original nunca é gravada no banco.
    /// </summary>
    public static class HashDeSenha
    {
        private static readonly PasswordHasher<Usuario> hasher = new PasswordHasher<Usuario>();

        // Hash usado quando o usuário não existe, para que a resposta demore o mesmo
        // tempo e não revele quais usernames estão cadastrados.
        private static readonly string hashDeUsuarioInexistente = Gerar(Guid.NewGuid().ToString());

        public static string Gerar(string senha)
        {
            return hasher.HashPassword(null, senha);
        }

        public static bool Conferir(string hashGravado, string senhaInformada)
        {
            bool usuarioExiste = !string.IsNullOrEmpty(hashGravado);

            try
            {
                var resultado = hasher.VerifyHashedPassword(
                    null,
                    usuarioExiste ? hashGravado : hashDeUsuarioInexistente,
                    senhaInformada ?? "");

                return usuarioExiste && resultado != PasswordVerificationResult.Failed;
            }
            catch (FormatException)
            {
                // Senha gravada em texto puro, de antes do uso de hash: não é aceita.
                return false;
            }
        }
    }
}
