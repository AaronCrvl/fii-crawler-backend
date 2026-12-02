using fiiCrawlerCore.Models;
using System.Threading.Tasks;
using System;
using Microsoft.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Linq;
using fiiCrawlerInfrastructure.DbContexts.Records;

namespace fiiCrawlerInfrastructure.DbContexts
{
    public class UsuarioContext
    {
        #region Variáveis Privadas
        private string connectionString = "";
        #endregion

        #region Construtor
        public UsuarioContext(IConfiguration configuracao)
        {
            this.connectionString = configuracao.GetConnectionString("fiiCrawler");
        }
        #endregion

        #region Métodos
        public async Task<bool> CriarUsuario(Usuario usuario)
        {
            try
            {
                await using (var connection = new SqlConnection(this.connectionString))
                {
                    await connection.ExecuteAsync("INSERT INTO [Usuario] ([USERNAME], [SENHA], [ID_CATEGORIA]) VALUES(@username, @senha, @categoria)",
                    new
                    {
                        username = usuario.username,
                        senha = usuario.senha,
                        categoria = usuario.categoria,
                    });
                }

                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Usuario> GetUsuario(int? id, string username)
        {
            try
            {
                UsuarioDB usuarioDb;
                if (id != null)
                    await using (var connection = new SqlConnection(this.connectionString))
                        usuarioDb = await connection.QueryFirstOrDefaultAsync<UsuarioDB>("SELECT [ID_USUARIO] AS id, [USERNAME] AS username, [SENHA] AS senha, CAST([ID_CATEGORIA] AS VARCHAR) AS categoria, '' AS tipo FROM [Usuario] WHERE [ID_USUARIO]=@id", new { id = id });
                else
                    await using (var connection = new SqlConnection(this.connectionString))
                        usuarioDb = await connection.QueryFirstOrDefaultAsync<UsuarioDB>("SELECT [ID_USUARIO] AS id, [USERNAME] AS username, [SENHA] AS senha, CAST([ID_CATEGORIA] AS VARCHAR) AS categoria, '' AS tipo FROM [Usuario] WHERE [USERNAME]=@username", new { username = username });

                Usuario usuario;
                usuario = usuarioDb == null ?
                    new Usuario { id = 0, username = "", senha = "", }
                    : new Usuario { id = usuarioDb.id, username = usuarioDb.username, senha = usuarioDb.senha, categoria = usuarioDb.categoria };

                return usuario;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> EditarUsuario(Usuario usuario)
        {
            try
            {
                await using (var connection = new SqlConnection(this.connectionString))
                {
                    await connection.ExecuteAsync("UPDATE [Usuario] SET [USERNAME]=@username, [SENHA]=@senha, [ID_CATEGORIA]=@categoria WHERE [ID_USUARIO]=@id",
                        new { id = usuario.id, username = usuario.username, senha = usuario.senha, categoria = usuario.categoria });
                }

                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> ExcluirUsuario(int idUsuario)
        {
            try
            {
                await using (var connection = new SqlConnection(this.connectionString))
                {
                    await connection.ExecuteAsync("DELETE FROM [Usuario] WHERE [ID_USUARIO]=@id",
                        new { id = idUsuario });
                }

                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion        
    }
}
