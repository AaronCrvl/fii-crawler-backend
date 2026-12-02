using fiiCrawlerCore.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace fiiCrawlerCore.Interfaces
{
    /// <summary>
    /// Contrato do gerenciamento de cache da aplicação.
    /// A implementação fica na Infrastructure.
    /// </summary>
    public interface IGerenciadorDeCache
    {
        string caminhoListaFii { get; }
        string caminhoDetalhamentoFii { get; }
        DateTime ultimaModificacaoLista { get; }
        DateTime ultimaModificacaoDetalhamento { get; }

        bool ExisteCacheLista();
        bool ExisteNoCacheDeDetalhamento(string codigoFii, string idUser);
        void LimparCacheLista();
        void LimparCacheDetalhamento();
        void SalvarCacheLista(List<FII> list);
        void SalvarCacheDetalhamento(FIIDetalhado fii);
        Task<List<FII>> RetornarDadosDeCacheLista();
        Task<FIIDetalhado> RetornarDadosDeCacheDetalhamento(string fiiBusca);
        Task<List<FIIDetalhado>> RetornarListaDadosDeCacheDetalhamento(string userId);
    }
}
