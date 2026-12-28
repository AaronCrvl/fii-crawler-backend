using fiiCrawlerInfrastructure.Autenticacao.Seguranca;
using fiiCrawlerCore.Interfaces;
using fiiCrawlerCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Threading.Tasks;

namespace fiiCrawlerApi.Controllers
{
    [Route("v1/autenticacao")]
    public class AutenticacaoController : Controller
    {
        #region Variáveis Privadas
        private readonly IUsuarioRepositorie repo;
        private readonly Token token;
        private readonly ILogger<AutenticacaoController> logger;
        #endregion

        #region Construtor
        public AutenticacaoController(IUsuarioRepositorie repo, Token token, ILogger<AutenticacaoController> logger)
        {
            this.repo = repo;
            this.token = token;
            this.logger = logger;
        }
        #endregion

        /// <summary>
        /// Confere o username e a senha com os usuários cadastrados
        /// e retorna o token JWT do usuário
        /// </summary>
        [HttpPost]
        [Route("autenticar")]
        public async Task<ActionResult> Autenticar([FromBody] Usuario model)
        {
            try
            {
                var usuario = await repo.AutenticarAsync(model?.username, model?.senha);

                // A mesma mensagem para usuário inexistente e senha errada,
                // para não revelar quais usernames estão cadastrados.
                if (usuario == null)
                    return Resposta(HttpStatusCode.Unauthorized, "Usuário ou senha inválidos.");

                // Os dados do token vêm do banco, nunca do corpo da requisição.
                return Resposta(HttpStatusCode.OK, token.GenerateToken(usuario));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao autenticar o usuário");
                return Resposta(HttpStatusCode.InternalServerError, "Não foi possível realizar o login. Tente novamente mais tarde.");
            }
        }

        private static ContentResult Resposta(HttpStatusCode status, object conteudo)
        {
            return new ContentResult
            {
                StatusCode = (int)status,
                Content = JsonConvert.SerializeObject(conteudo),
                ContentType = "application/json",
            };
        }
    }
}
