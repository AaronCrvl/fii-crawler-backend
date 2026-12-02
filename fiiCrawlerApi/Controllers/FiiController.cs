using fiiCrawlerInfrastructure.Autenticacao.Seguranca;
using fiiCrawlerCore.Models;
using fiiCrawlerCore.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace fiiCrawlerApi.Controllers
{
    [Route("v1/fii")]
    public class FIIController : Controller
    {
        #region Variáveis Privadas
        private readonly IGerenciadorDeCache cache;
        private readonly ICrawler crawler;
        private readonly IConfiguration configuracao;
        #endregion

        #region Construtor
        public FIIController(IGerenciadorDeCache cache, ICrawler crawler, IConfiguration configuracao)
        {
            this.cache = cache;
            this.crawler = crawler;
            this.configuracao = configuracao;
        }
        #endregion

        /// <summary>
        /// Retornar lista de FII's.        
        /// </summary>
        [HttpGet]        
        [Route("listaResumo")]
        //https://localhost:44304/v1/fii/listaResumo        
        public async Task<ActionResult> BuscarListaResumidaFundosInvestimento()
        {
            try
            {              
                // prevenir chamadas de origens externas além da aplicação visto que o método
                // estará disponível na API e não terá autorização sobre o mesmo.
                HttpContext.Response.Headers["Access-Control-Allow-Origin"] = configuracao["Enviroment:Dev"];
                HttpContext.Response.Headers["Access-Control-Allow-Methods"] = "GET";

                List<FII> dados = new List<FII>();
                dados = cache.RetornarDadosDeCacheLista().Result;

                HttpContext.Response.StatusCode = (int)HttpStatusCode.OK;
                ContentResult res200 = new ContentResult();
                res200.Content = JsonConvert.SerializeObject(dados);
                res200.ContentType = "application/json";
                return res200;
            }
            catch (Exception ex)
            {
                HttpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                ContentResult res500 = new ContentResult();
                res500.Content = ex.Message;
                return res500;
            }
        }

        /// <summary>
        /// Retornar informações detalhadas de um FII's específico.
        /// </summary>
        [HttpGet]
        [Route("buscarFundo/{fiiBusca}")]
        [Authorize]
        //https://localhost:44304/v1/fii/fiiBusca
        public async Task<ActionResult> BuscarFundoDeInvestimento([FromRoute] string fiiBusca, string userId)
        {
            try
            {             
                HttpContext.Response.Headers["Access-Control-Allow-Origin"] = "*";
                HttpContext.Response.Headers["Access-Control-Allow-Methods"] = "GET";

                var fundo = new FIIDetalhado();
                if (cache.ExisteNoCacheDeDetalhamento(fiiBusca, userId))
                    fundo = cache.RetornarDadosDeCacheDetalhamento(fiiBusca).Result;
                else
                {
                    fundo = crawler.CrawlInformacaoFIIAsync(fiiBusca).Result;
                    fundo.userId = userId;
                    cache.SalvarCacheDetalhamento(fundo);
                }


                if (fundo.codigoFii == "")
                {
                    HttpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    ContentResult res400 = new ContentResult();
                    res400.Content = $"O FII '{fiiBusca}' não foi encontrado na lista de Fundos de Investimento disponíveis.";
                    res400.ContentType = "application/json";
                    return res400;
                }
                else
                {
                    HttpContext.Response.StatusCode = (int)HttpStatusCode.OK;
                    ContentResult res200 = new ContentResult();
                    res200.Content = JsonConvert.SerializeObject(fundo);
                    res200.ContentType = "application/json";
                    return res200;
                }
            }
            catch (Exception ex)
            {
                HttpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                ContentResult res500 = new ContentResult();
                res500.Content = ex.Message;
                return res500;
            }
        }

        [HttpGet]
        [Authorize]
        [Route("listaFIIusuario")]
        //https://localhost:44304/v1/fii/listaFIIusuario
        public async Task<ActionResult> ListagemFIICarteiraUsuario([FromQuery] string userID)
        {
            try
            {              
                HttpContext.Response.Headers["Access-Control-Allow-Origin"] = "*";
                HttpContext.Response.Headers["Access-Control-Allow-Methods"] = "GET";

                List<FIIDetalhado> dados = new List<FIIDetalhado>();
                dados = cache.RetornarListaDadosDeCacheDetalhamento(userID).Result;

                HttpContext.Response.StatusCode = (int)HttpStatusCode.OK;
                ContentResult res200 = new ContentResult();
                res200.Content = JsonConvert.SerializeObject(dados);
                res200.ContentType = "application/json";
                return res200;
            }
            catch (Exception ex)
            {
                HttpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                ContentResult res500 = new ContentResult();
                res500.Content = ex.Message;
                return res500;
            }
        }

        /// <summary>
        /// Efetuar compra de uma quantidade de cotas de um FII
        /// </summary>
        [HttpPost]
        [Authorize]
        [Route("registrarCompra")]
        //https://localhost:44304/v1/fii/registrarCompra
        public async Task<ActionResult> RegistrarCompra([FromBody] Transacao transacao)
        {
            try
            {               
                HttpContext.Response.Headers["Access-Control-Allow-Origin"] = "*";
                HttpContext.Response.Headers["Access-Control-Allow-Methods"] = "POST";

                HttpContext.Response.StatusCode = (int)HttpStatusCode.OK;
                ContentResult res200 = new ContentResult();
                res200.Content = $"Compra de {transacao.qtdCotas} cotas fundo {transacao.codigoFII} registrada com sucesso!";
                res200.ContentType = "application/json";
                return res200;

            }
            catch (Exception ex)
            {
                HttpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                ContentResult res500 = new ContentResult();
                res500.Content = ex.Message;
                return res500;
            }
        }
    }
}
