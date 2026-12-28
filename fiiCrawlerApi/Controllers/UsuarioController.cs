using fiiCrawlerCore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net;
using System;
using System.Threading.Tasks;
using fiiCrawlerCore.Interfaces;
using System.Security.Claims;

namespace fiiCrawlerApi.Controllers
{
    [Route("v1/usuario")]
    public class UsuarioController : Controller
    {
        #region Variáveis Privadas
        private readonly IUsuarioRepositorie repo;
        private readonly ILogger<UsuarioController> logger;
        #endregion

        #region Construtor
        public UsuarioController(IUsuarioRepositorie repo, ILogger<UsuarioController> logger)
        {
            this.repo = repo;
            this.logger = logger;
        }
        #endregion

        // O usuário logado vem do token assinado. Os dados da requisição
        // não servem para isso, porque qualquer pessoa pode alterá-los.
        private int IdUsuarioLogado => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        // Nunca devolver a senha, nem o hash dela
        private static object SemSenha(Usuario usuario) =>
            new { usuario.id, usuario.username, usuario.categoria };

        /// <summary>
        /// Criar um usuário
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        [Route("criarUsuario")]
        //https://localhost:44304/v1/usuario/criarUsuario
        public async Task<ActionResult> criarUsuario([FromBody] Usuario usuario)
        {
            try
            {
                var novoUsuario = await repo.CriarUsuario(usuario);

                return new ContentResult
                {
                    StatusCode = (int)HttpStatusCode.Created,
                    ContentType = "application/json",
                    Content = JsonConvert.SerializeObject(SemSenha(novoUsuario)),
                };
            }
            catch (ArgumentException ex)
            {
                return new ContentResult
                {
                    ContentType = "application/json",
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Content = JsonConvert.SerializeObject(ex.Message),
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao criar o usuário");
                return new ContentResult
                {
                    ContentType = "application/json",
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    Content = JsonConvert.SerializeObject("Não foi possível criar o usuário."),
                };
            }
        }

        /// <summary>
        /// Retornar dados do usuário logado
        /// </summary>
        [HttpGet]
        [Authorize]
        [Route("retornarUsuario")]
        //https://localhost:44304/v1/usuario/retornarUsuario        
        public async Task<ActionResult> getDadosUsuario()
        {
            try
            {
                HttpContext.Response.Headers["Access-Control-Allow-Origin"] = "*";
                HttpContext.Response.Headers["Access-Control-Allow-Methods"] = "GET";

                var usuario = await repo.BuscarUsuarioAsync(IdUsuarioLogado, User.Identity.Name);

                return new ContentResult
                {
                    StatusCode = (int)HttpStatusCode.OK,
                    ContentType = "application/json",
                    Content = JsonConvert.SerializeObject(SemSenha(usuario)),
                };
            }
            catch (Exception ex)
            {
                return new ContentResult
                {
                    ContentType = "application/json",
                    StatusCode = (int)HttpStatusCode.InternalServerError,                    
                    Content = JsonConvert.SerializeObject(ex.Message),
                };                
            }
        }

        /// <summary>
        /// Altear dados do usuário      
        /// </summary>
        [HttpPut]
        [Authorize]
        [Route("alterarUsuario")]
        //https://localhost:44304/v1/usuario/alterarUsuario        
        public async Task<ActionResult> alterarUsuario([FromBody] Usuario usuario)
        {
            try
            {
                HttpContext.Response.Headers["Access-Control-Allow-Origin"] = "*";
                HttpContext.Response.Headers["Access-Control-Allow-Methods"] = "PUT";

                usuario.id = IdUsuarioLogado;
                await repo.EditarUsuario(usuario);

                return new ContentResult
                {
                    StatusCode = (int)HttpStatusCode.OK,
                    ContentType = "application/json",
                    Content = JsonConvert.SerializeObject(SemSenha(usuario)),
                };
            }
            catch (Exception ex)
            {
                return new ContentResult
                {
                    ContentType = "application/json",
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    Content = JsonConvert.SerializeObject(ex.Message),
                };
            }
        }

        /// <summary>
        /// Altear dados do usuário      
        /// </summary>
        [HttpDelete]
        [Authorize]
        [Route("excluirConta")]
        //https://localhost:44304/v1/usuario/excluirConta        
        public async Task<ActionResult> excluirUsuario()
        {
            try
            {
                HttpContext.Response.Headers["Access-Control-Allow-Origin"] = "*";
                HttpContext.Response.Headers["Access-Control-Allow-Methods"] = "DELETE";

                if(await repo.ExcluirUsuario(new Usuario { id = IdUsuarioLogado }))
                return new ContentResult
                {
                    StatusCode = (int)HttpStatusCode.OK,
                    ContentType = "application/json",
                    Content = JsonConvert.SerializeObject("Exclusão feita com sucesso."),
                };
                else
                    return new ContentResult
                    {
                        StatusCode = (int)HttpStatusCode.NotAcceptable,
                        ContentType = "application/json",
                        Content = JsonConvert.SerializeObject("Ocorreu algum problema ao tentar excluir a conta de usuário."),
                    };
            }
            catch (Exception ex)
            {
                return new ContentResult
                {
                    ContentType = "application/json",
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    Content = JsonConvert.SerializeObject(ex.Message),
                };
            }
        }
    }
}
