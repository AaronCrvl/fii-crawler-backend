using fiiCrawlerCore.Interfaces;
using fiiCrawlerCore.Models;
using fiiCrawlerInfrastructure.Autenticacao.Seguranca;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace ApiTests.TestCases.IntegrationTests
{
    public class AutenticacaoTests
    {
        #region Variáveis Privadas
        // Chaves aleatórias, criadas a cada execução dos testes
        private readonly string chave = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
        private WebApplicationFactory<fiiCrawlerApi.Program> api;
        private HttpClient cliente;
        private RepositorioFalso repositorio;
        #endregion

        #region Setup
        [SetUp]
        public void Setup()
        {
            repositorio = new RepositorioFalso();
            api = CriarApi(chave);
            cliente = api.CreateClient();
        }

        [TearDown]
        public void TearDown()
        {
            cliente.Dispose();
            api.Dispose();
        }

        private WebApplicationFactory<fiiCrawlerApi.Program> CriarApi(string chaveJwt)
        {
            return new WebApplicationFactory<fiiCrawlerApi.Program>().WithWebHostBuilder(builder =>
            {
                builder.UseSetting("Jwt:Key", chaveJwt);
                builder.ConfigureTestServices(services => services.AddSingleton<IUsuarioRepositorie>(repositorio));
            });
        }

        private Task<HttpResponseMessage> Logar(string username, string senha)
        {
            return cliente.PostAsJsonAsync("v1/autenticacao/autenticar", new { username, senha });
        }

        private async Task UsarTokenDoLogin()
        {
            var resposta = await Logar("aaron", "senha-correta");
            var token = JObject.Parse(await resposta.Content.ReadAsStringAsync())["Token"].ToString();
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        #endregion

        #region Login
        [Test]
        public async Task SenhaCorreta_RetornaTokenAceitoPelaApi()
        {
            await UsarTokenDoLogin();

            var resposta = await cliente.GetAsync("v1/usuario/retornarUsuario");

            Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        }

        [Test]
        public async Task SenhaErradaEUsuarioInexistente_SaoRecusadosComAMesmaMensagem()
        {
            var senhaErrada = await Logar("aaron", "senha-errada");
            var usuarioInexistente = await Logar("ninguem", "senha-correta");

            Assert.AreEqual(HttpStatusCode.Unauthorized, senhaErrada.StatusCode);
            Assert.AreEqual(HttpStatusCode.Unauthorized, usuarioInexistente.StatusCode);
            Assert.AreEqual(
                await senhaErrada.Content.ReadAsStringAsync(),
                await usuarioInexistente.Content.ReadAsStringAsync());
        }

        [Test]
        public async Task SemCorpoOuSemSenha_ERecusado()
        {
            var semCorpo = await cliente.PostAsync("v1/autenticacao/autenticar", null);
            var semSenha = await Logar("aaron", null);

            Assert.AreNotEqual(HttpStatusCode.OK, semCorpo.StatusCode);
            Assert.AreEqual(HttpStatusCode.Unauthorized, semSenha.StatusCode);
        }
        #endregion

        #region Token
        [Test]
        public async Task RotaProtegida_SemToken_ERecusada()
        {
            var resposta = await cliente.GetAsync("v1/usuario/retornarUsuario");

            Assert.AreEqual(HttpStatusCode.Unauthorized, resposta.StatusCode);
        }

        [Test]
        public async Task TokenAssinadoComOutraChave_ERecusado()
        {
            using var outraApi = CriarApi(Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N"));
            var tokenFalso = outraApi.Services.GetRequiredService<Token>().GenerateToken(repositorio.Aaron).Token;
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenFalso);

            var resposta = await cliente.GetAsync("v1/usuario/retornarUsuario");

            Assert.AreEqual(HttpStatusCode.Unauthorized, resposta.StatusCode);
        }

        [TestCase("")]
        [TestCase("chave-curta")]
        public void ChaveAusenteOuCurta_ImpedeAApiDeIniciar(string chaveInvalida)
        {
            using var apiSemChave = CriarApi(chaveInvalida);

            Assert.Throws<InvalidOperationException>(() => apiSemChave.CreateClient());
        }
        #endregion

        #region Dados do usuário
        [Test]
        public async Task RetornarUsuario_NaoDevolveASenha()
        {
            await UsarTokenDoLogin();

            var corpo = await cliente.GetStringAsync("v1/usuario/retornarUsuario");

            StringAssert.Contains("aaron", corpo);
            StringAssert.DoesNotContain("senha", corpo);
        }

        [Test]
        public async Task AlterarEExcluir_UsamOUsuarioDoTokenENaoOIdDoCorpo()
        {
            await UsarTokenDoLogin();

            await cliente.PutAsJsonAsync("v1/usuario/alterarUsuario", new { id = 99, username = "aaron", senha = "nova-senha", categoria = "1" });
            await cliente.DeleteAsync("v1/usuario/excluirConta");

            Assert.AreEqual(repositorio.Aaron.id, repositorio.IdEditado);
            Assert.AreEqual(repositorio.Aaron.id, repositorio.IdExcluido);
        }
        #endregion

        #region Hash da senha
        [Test]
        public void HashDeSenha_ConfereSomenteASenhaOriginal()
        {
            var hash = HashDeSenha.Gerar("senha-correta");

            Assert.IsTrue(HashDeSenha.Conferir(hash, "senha-correta"));
            Assert.IsFalse(HashDeSenha.Conferir(hash, "senha-errada"));
            Assert.AreNotEqual(hash, HashDeSenha.Gerar("senha-correta"), "cada hash deve ter o seu próprio salt");
        }

        [Test]
        public void HashDeSenha_NaoAceitaSenhaGravadaEmTextoPuro()
        {
            Assert.IsFalse(HashDeSenha.Conferir("senha-correta", "senha-correta"));
            Assert.IsFalse(HashDeSenha.Conferir("teste123", "teste123")); // também é um base64 válido
            Assert.IsFalse(HashDeSenha.Conferir("", ""));
        }
        #endregion

        private class RepositorioFalso : IUsuarioRepositorie
        {
            public Usuario Aaron { get; } = new Usuario { id = 7, username = "aaron", senha = HashDeSenha.Gerar("senha-correta"), categoria = "1" };
            public int IdEditado { get; private set; }
            public int IdExcluido { get; private set; }

            public Task<Usuario> AutenticarAsync(string username, string senha) =>
                Task.FromResult(HashDeSenha.Conferir(username == Aaron.username ? Aaron.senha : "", senha) ? Aaron : null);

            public Task<Usuario> BuscarUsuarioAsync(int? id, string username) => Task.FromResult(Aaron);

            public Task<Usuario> CriarUsuario(Usuario usuario) => Task.FromResult(usuario);

            public Task<Usuario> EditarUsuario(Usuario usuario)
            {
                IdEditado = usuario.id;
                return Task.FromResult(usuario);
            }

            public Task<bool> ExcluirUsuario(Usuario usuario)
            {
                IdExcluido = usuario.id;
                return Task.FromResult(true);
            }
        }
    }
}
