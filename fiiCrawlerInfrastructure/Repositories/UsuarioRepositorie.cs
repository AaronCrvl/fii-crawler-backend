using fiiCrawlerInfrastructure.Autenticacao.Seguranca;
using fiiCrawlerInfrastructure.DbContexts;
using fiiCrawlerCore.Models;
using fiiCrawlerCore.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace fiiCrawlerInfrastructure.Repositories
{
    public class UsuarioRepositorie : IUsuarioRepositorie
    {
        #region Variáveis Privadas
        private readonly UsuarioContext contexto;
        #endregion

        #region Propriedades
        public int Id { get; set; }
        public string Username { get; set; }
        public string Senha { get; set; }
        public string Categoria { get; set; }
        #endregion

        #region Construtor
        public UsuarioRepositorie(UsuarioContext contexto)
        {
            this.contexto = contexto;
        }
        #endregion

        #region Métodos
        private static void ValidarDadosUsuario(Usuario usuario)
        {
            if (usuario?.username == null || usuario.username.Length <= 1)
                throw new System.ArgumentException("Este username não é válido");

            if (usuario.senha == null || usuario.senha.Length < 8)
                throw new System.ArgumentException("A senha deve conter 8 ou mais caracteres");

            List<char> caracteresInvalidos = new List<char> { '@', '#', '!', '%', '&', '*', '(', ')', '+', '-', '/', };
            foreach (char caractere in caracteresInvalidos)
                if(usuario.username.Contains(caractere))
                    throw new System.ArgumentException("O username escolhido contém caracteres inválidos.");
        }

        public async Task<Usuario> BuscarUsuarioAsync(int? id, string username)
        {
            if (username.Length <= 1)
                throw new System.Exception("Este username não é válido");

            if (id == null)
                return await contexto.GetUsuario(null, username);
            else
                return await contexto.GetUsuario(id, username);
        }       

        public async Task<Usuario> AutenticarAsync(string username, string senha)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(senha))
                return null;

            // GetUsuario retorna um usuário vazio (id 0 e senha "") quando não encontra o username
            Usuario usuario = await contexto.GetUsuario(null, username);
            return HashDeSenha.Conferir(usuario.senha, senha) ? usuario : null;
        }

        private static Usuario ComSenhaEmHash(Usuario usuario)
        {
            return new Usuario
            {
                id = usuario.id,
                username = usuario.username,
                senha = HashDeSenha.Gerar(usuario.senha),
                categoria = usuario.categoria,
            };
        }

        public async Task<Usuario> CriarUsuario(Usuario usuarioASerCriado)
        {
            ValidarDadosUsuario(usuarioASerCriado);
            if ((await contexto.GetUsuario(null, usuarioASerCriado.username)).id != 0)
                throw new System.ArgumentException("Este username já está em uso");

            await contexto.CriarUsuario(ComSenhaEmHash(usuarioASerCriado));
            Usuario novoUsuario = await contexto.GetUsuario(null, usuarioASerCriado.username);
            return novoUsuario;
        }

        public async Task<Usuario> EditarUsuario(Usuario usuarioASerEditado)
        {
            ValidarDadosUsuario(usuarioASerEditado);
            await contexto.EditarUsuario(ComSenhaEmHash(usuarioASerEditado));
            Usuario usuarioEditado = await contexto.GetUsuario(null, usuarioASerEditado.username);
            return usuarioEditado;
        }

        public async Task<bool> ExcluirUsuario(Usuario usuarioASerCriado)
        {
            return await contexto.ExcluirUsuario(usuarioASerCriado.id);
        }
        #endregion
    }
}
