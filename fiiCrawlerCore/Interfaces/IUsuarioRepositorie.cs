using fiiCrawlerCore.Models;
using System.Threading.Tasks;

namespace fiiCrawlerCore.Interfaces
{
    /// <summary>
    /// Contrato do repositório de usuários.
    /// A implementação fica na Infrastructure.
    /// </summary>
    public interface IUsuarioRepositorie
    {
        Task<Usuario> BuscarUsuarioAsync(int? id, string username);
        /// <summary>
        /// Retorna o usuário quando a senha confere, ou null quando não confere.
        /// </summary>
        Task<Usuario> AutenticarAsync(string username, string senha);
        Task<Usuario> CriarUsuario(Usuario usuarioASerCriado);
        Task<Usuario> EditarUsuario(Usuario usuarioASerEditado);
        Task<bool> ExcluirUsuario(Usuario usuarioASerCriado);
    }
}
