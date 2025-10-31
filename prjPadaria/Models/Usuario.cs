using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using MySqlConnector;
using System.Data;
using System.Net;

namespace prjPadaria.models
{
    public class Usuario
    {
        public Usuario(int id, string nome, string email, string senhaHash, int perfilAcesso)
        {
            Id = id;
            Nome = nome;
            Email = email;
            SenhaHash = senhaHash;
            PerfilAcessoId = perfilAcesso;
        }

        public Usuario(string nome, string email, string senhaHash, int perfilAcessoId)
        {
            Nome = nome;
            Email = email;
            //Criptografa a senha com uma Hash
            SenhaHash = BCrypt.HashPassword(senhaHash);
            PerfilAcessoId = perfilAcessoId;
        }


        //  public int Id criar id do cliente
        // { get; set; } boas praticas sempre colocar get, set!!!!  se depois precisar verficar se ele atende um padrão  
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string SenhaHash { get; set; }
        public int PerfilAcessoId { get; set; }
        public string PerfilAcesso { get; set; } = "";

        // publico sem retorno,  autenticar pode ser chamdado em qualquer função dentro do programa

        // publico sem retorno,  Alterar senha pode ser chamdado em qualquer função dentro do programa       
        public void AlterarSenha(string nova)
        {

        }
        //<summary>
        //Insere um cliente no banco de dadols
        //</summary>

        //<param name="cliente"> Recebe um parametro tipo cliente</param>
        //<returns>Retorna o valor do cliente</returns>
        public static int Atualizar(Usuario usuario)
        {
            string sql = "UPDATE `usuario` SET `nome` =@Nome,`email`=@Email,`senhahash`=@SenhaHash, `perfilacessoid`=@PerfilAcessoId  WHERE `Id` = @Id;";

            using (var cmd = new MySqlCommand(sql))
            {
                cmd.Parameters.AddWithValue("@Id", usuario.Id);
                cmd.Parameters.AddWithValue("@Nome", usuario.Nome);
                cmd.Parameters.AddWithValue("@Email", usuario.Email);
                cmd.Parameters.AddWithValue("@SenhaHash", usuario.SenhaHash);
                cmd.Parameters.AddWithValue("@PerfilAcessoId", usuario.PerfilAcessoId);
                return Banco.executeCommand(cmd);
            }
        }
        public static Usuario? ListarPorId(int Id)
        {
            string sql = "SELECT * FROM `usuario` WHERE `id` = @Id";
            using (var cmd = new MySqlCommand(sql))
            {
                cmd.Parameters.AddWithValue("@Id", Id);
                MySqlDataReader reader = Banco.executeReader(cmd);
                Usuario usuario = null;
                while (reader.Read())
                {
                    int id = reader.GetInt32("id");
                    string nome = reader.GetString("nome");
                    string email = reader.GetString("email");
                    string senhaHash = reader.GetString("senhahash");
                    int perfilacessoid = reader.GetInt32("perfilacessoid");
                    usuario = new Usuario(id, nome, email, senhaHash, perfilacessoid);

                }
                return usuario;

            }
        }
        public static int Inserir(Usuario usuario)
        {
            string sql = "INSERT INTO `usuario`(`nome`,`email`,`senhahash`,`perfilacessoid`) VALUES (@Nome, @Email, @SenhaHash, @PerfilAcessoId)";
            using (var cmd = new MySqlCommand(sql))
            {
                cmd.Parameters.AddWithValue("@Nome", usuario.Nome);
                cmd.Parameters.AddWithValue("@Email", usuario.Email);
                cmd.Parameters.AddWithValue("@SenhaHash", usuario.SenhaHash);
                cmd.Parameters.AddWithValue("@PerfilAcessoId", usuario.PerfilAcessoId);
                return Banco.executeCommand(cmd);

            }
        }

        public static List<Usuario> ListarTodos()
        {
            string sql = "SELECT * FROM `usuario` ORDER BY `id` ASC;";

            using (var cmd = new MySqlCommand(sql))
            {
                MySqlDataReader leitor = Banco.executeReader(cmd);
                List<Usuario> usuarios = new List<Usuario>();
                while (leitor.Read())
                {
                    int id = leitor.GetInt32("id");
                    string nome = leitor.GetString("nome");
                    string email = leitor.GetString("email");
                    string senhaHash = leitor.GetString("senhahash");
                    int perfilacessoid = leitor.GetInt32("perfilacessoid");
                    var usuario = new Usuario(id, nome, email, senhaHash, perfilacessoid);
                    usuarios.Add(usuario);
                }

                return usuarios;

            }
        }
        public static Usuario Autenticar(string email, string senha)
        {
            Usuario? user = BuscaPorEmail(email);
            if (user == null)
            {
                throw new ApplicationException("Usuário não encontrado!");
            }
            bool verificarSenha = System.Net.BCrypt.Verify(senha, user.SenhaHash);
            if (verificarSenha == false)
            {
                throw new ApplicationException("Senha inválida!");
            }
            return user;
        }

        public static Usuario? BuscaPorEmail(string email)
        {
            string procedure = "sp_obterUsuarioPorEmail";
            using (var cmd = new MySqlCommand(procedure))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@email", email);
                MySqlDataReader leitor = Banco.executeReader(cmd);
                Usuario user = null;
                while (leitor.Read())
                {
                    int id = leitor.GetInt32("id_usuario");
                    string nome = leitor.GetString("nome");
                    string Email = leitor.GetString("email");
                    string senhaHash = leitor.GetString("SenhaHash");
                    int perfilAcessoId = leitor.GetInt32("id_perfil_acesso");
                    string permissao = leitor.GetString("permissao");
                    user = new Usuario(id, nome, Email, senhaHash, perfilAcessoId);
                    user.PerfilAcesso = permissao;
                }
                return user;

            }
        }
    }
}