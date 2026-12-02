using Newtonsoft.Json;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;

namespace ApiTests.TestCases.UnitTests
{
    public class UnitTest1
    {
        #region Variáveis Privadas
        private fiiCrawlerCore.Models.FIIDetalhado fiiDetalhamentoTeste =
            new fiiCrawlerCore.Models.FIIDetalhado
            {
                codigoFii = "tepp11",
                nomeCompleto = "TELLUS PROPERTIES - FDO INV. IMO",
                variacao = "- 0,10%",
                cota = "R$ 91,31",
            };
        private string pathParaAmbienteDeTeste = @"C:\Users\aaron\source\repos\fiiCrawler_Backend\fiiCrawlerApi\Cache\CacheFiles";
        private string pathListaFii = Path.Combine(Environment.CurrentDirectory, @"StaticData\ListaFII.json");
        private List<fiiCrawlerCore.Models.FII> listaFiiTeste = null;
        #endregion

        #region Setup
        [SetUp]
        public void Setup()
        {
            try
            {
                listaFiiTeste = JsonConvert.DeserializeObject<List<fiiCrawlerCore.Models.FII>>(
                    File.ReadAllText(
                        // ajuste para casos de teste
                        this.pathListaFii.Contains("\\bin\\Debug\\net5.0") ?
                        $@"{this.pathParaAmbienteDeTeste}\\FIIDetailCache.json" : this.pathListaFii
                    )
                );
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion        

        #region Testes Unitários - Cache
        [Test]
        public void SalvarCacheLista()
        {
            try
            {
                if (listaFiiTeste != null)
                {
                    var gerenciador = new fiiCrawlerInfrastructure.Cache.GerenciadorDeCache();
                    if (gerenciador.ExisteCacheLista())
                    {
                        gerenciador.LimparCacheLista();
                        gerenciador.SalvarCacheLista(listaFiiTeste);
                    }
                    else
                        gerenciador.SalvarCacheLista(listaFiiTeste);

                    Console.Write("Sucesso. Verifique o arquivo de cache e sua data de alteração. ");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        [Test]
        public void SalvarCacheDetalhamento()
        {
            try
            {
                var gerenciador = new fiiCrawlerInfrastructure.Cache.GerenciadorDeCache();
                if (gerenciador.ExisteNoCacheDeDetalhamento(fiiDetalhamentoTeste.codigoFii, "1"))
                {
                    gerenciador.LimparCacheDetalhamento();
                    gerenciador.SalvarCacheDetalhamento(fiiDetalhamentoTeste);
                }
                else
                    gerenciador.SalvarCacheDetalhamento(fiiDetalhamentoTeste);

                Console.Write("Sucesso. Verifique o arquivo de cache e sua data de alteração. ");

            }
            catch (Exception)
            {
                throw;
            }
        }

        [Test]
        public void RetornaDadosDetalhametoFii()
        {
            try
            {
                var gerenciador = new fiiCrawlerInfrastructure.Cache.GerenciadorDeCache();

                #region Casos de Teste
                string fii1 = "tepp11";
                if (gerenciador.ExisteNoCacheDeDetalhamento(fii1, "1"))
                {
                    var fundo = gerenciador.RetornarDadosDeCacheDetalhamento(fiiDetalhamentoTeste.codigoFii).Result;
                    Console.WriteLine($"Fundo Detalhado!");
                    Console.WriteLine($"Código: {fundo.codigoFii}");
                    Console.WriteLine($"Nome Completo: {fundo.nomeCompleto}");
                    Console.WriteLine($"Cota: {fundo.cota}");
                    Console.WriteLine($"Valorização: {fundo.valorizacao}");
                }
                else
                {
                    var fundo = new fiiCrawlerInfrastructure.WebScraper.Crawler().CrawlInformacaoFIIAsync(fii1).Result;
                    if (!gerenciador.ExisteNoCacheDeDetalhamento(fii1, "1"))
                        gerenciador.SalvarCacheDetalhamento(fundo);

                    Console.WriteLine($"Fundo Detalhado!");
                    Console.WriteLine($"Código: {fundo.codigoFii}");
                    Console.WriteLine($"Nome Completo: {fundo.nomeCompleto}");
                    Console.WriteLine($"Cota: {fundo.cota}");
                    Console.WriteLine($"Valorização: {fundo.valorizacao}");
                }

                Console.WriteLine();
                Console.WriteLine();

                string fii2 = "hgff11";
                if (gerenciador.ExisteNoCacheDeDetalhamento(fii2, "1"))
                {
                    var fundo = gerenciador.RetornarDadosDeCacheDetalhamento(fii2).Result;
                    Console.WriteLine($"Fundo Detalhado!");
                    Console.WriteLine($"Código: {fundo.codigoFii}");
                    Console.WriteLine($"Nome Completo: {fundo.nomeCompleto}");
                    Console.WriteLine($"Cota: {fundo.cota}");
                    Console.WriteLine($"Valorização: {fundo.valorizacao}");
                }
                else
                {
                    var fundo = new fiiCrawlerInfrastructure.WebScraper.Crawler().CrawlInformacaoFIIAsync(fii2).Result;
                    if (!gerenciador.ExisteNoCacheDeDetalhamento(fii1, "1"))
                        gerenciador.SalvarCacheDetalhamento(fundo);

                    Console.WriteLine($"Fundo Detalhado!");
                    Console.WriteLine($"Código: {fundo.codigoFii}");
                    Console.WriteLine($"Nome Completo: {fundo.nomeCompleto}");
                    Console.WriteLine($"Cota: {fundo.cota}");
                    Console.WriteLine($"Valorização: {fundo.valorizacao}");
                }

                Console.WriteLine();
                Console.WriteLine();

                string fii3 = "bcff11";
                if (gerenciador.ExisteNoCacheDeDetalhamento(fii3, "1"))
                {
                    var fundo = gerenciador.RetornarDadosDeCacheDetalhamento(fii3).Result;
                    Console.WriteLine($"Fundo Detalhado!");
                    Console.WriteLine($"Código: {fundo.codigoFii}");
                    Console.WriteLine($"Nome Completo: {fundo.nomeCompleto}");
                    Console.WriteLine($"Cota: {fundo.cota}");
                    Console.WriteLine($"Valorização: {fundo.valorizacao}");
                }
                else
                {
                    var fundo = new fiiCrawlerInfrastructure.WebScraper.Crawler().CrawlInformacaoFIIAsync(fii3).Result;
                    if (!gerenciador.ExisteNoCacheDeDetalhamento(fii1, "1"))
                        gerenciador.SalvarCacheDetalhamento(fundo);

                    Console.WriteLine($"Fundo Detalhado!");
                    Console.WriteLine($"Código: {fundo.codigoFii}");
                    Console.WriteLine($"Nome Completo: {fundo.nomeCompleto}");
                    Console.WriteLine($"Cota: {fundo.cota}");
                    Console.WriteLine($"Valorização: {fundo.valorizacao}");
                }
                #endregion                
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion        
    }
}