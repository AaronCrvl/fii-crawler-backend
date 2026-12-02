using fiiCrawlerCore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace fiiCrawlerCore.Interfaces
{
    /// <summary>
    /// Contrato de Web Crawling dos dados de FII's.
    /// A implementação fica na Infrastructure.
    /// </summary>
    public interface ICrawler
    {
        Task<List<FII>> CrawlListaResumoFiiAsync();
        Task<FIIDetalhado> CrawlInformacaoFIIAsync(string codigoFii);
        Task<List<List<Noticia>>> CrawlNoticiasFIIAsync(string[] codigos);
    }
}
