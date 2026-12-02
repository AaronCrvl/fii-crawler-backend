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
        Task<Usuario> CriarUsuario(Usuario usuarioASerCriado);
        Task<Usuario> EditarUsuario(Usuario usuarioASerEditado);
        Task<bool> ExcluirUsuario(Usuario usuarioASerCriado);
    }
}
