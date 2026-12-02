using fiiCrawlerCore.Models;
using fiiCrawlerCore.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace fiiCrawlerApi.Controllers
{
    public class NoticiasController : Controller
    {
        #region Variáveis Privadas
        private readonly ICrawler crawler;
        #endregion

        #region Construtor
        public NoticiasController(ICrawler crawler)
        {
            this.crawler = crawler;
        }
        #endregion

        [HttpGet]
        [Authorize]
        [Route("noticiasDaCarteira")]
        public async Task<ActionResult> getNewsAsync(string[] codigos)
        {
            try
            {
                var lista = await crawler.CrawlNoticiasFIIAsync(codigos);

                return new ContentResult
                {
                    StatusCode = (int)System.Net.HttpStatusCode.OK,
                    ContentType = "application/json",
                    Content = System.Text.Json.JsonSerializer.Serialize(lista),
                };
            }
            catch (System.Exception)
            {
                return new ContentResult
                {
                    StatusCode = (int)System.Net.HttpStatusCode.InternalServerError,
                    ContentType = "application/json",
                    Content = "Ocorreu algum problema ao retornar as noticias.",
                };
            }
        }
    }
}
