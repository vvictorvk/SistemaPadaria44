using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace prjPadaria.models
{
    public class Cliente
    {
        public Cliente(string nome, string telefone, string email)
        {
            Nome = nome;
            Telefone = telefone;
            Email = email;
        }

        public Cliente(int id, string nome, string telefone, string email)
        {
            Id = id;
            Nome = nome;
            Telefone = telefone;
            Email = email;
        }
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Telefone { get; set; }
        public string Email { get; set; }

        public static int Atualizar(Cliente cliente)
        {
            string sql = "UPDATE `cliente` SET `nome` =@Nome, `telefone`=@Telefone ,`email`=@Email  WHERE `Id` = @Id;";

            using (var cmd = new MySqlCommand(sql))
            {
                cmd.Parameters.AddWithValue("@Id", cliente.Id);
                cmd.Parameters.AddWithValue("@Nome", cliente.Nome);
                cmd.Parameters.AddWithValue("@Telefone", cliente.Telefone);
                cmd.Parameters.AddWithValue("@Email", cliente.Email);
                return Banco.executeCommand(cmd);
            }
        }
        public static Cliente? ListarPorId(int Id)
        {
            string sql = "SELECT * FROM `cliente` WHERE `id` = @Id";
            using (var cmd = new MySqlCommand(sql))
            {
                cmd.Parameters.AddWithValue("@Id", Id);
                MySqlDataReader reader = Banco.executeReader(cmd);
                Cliente cliente = null;
                while (reader.Read())
                {
                    int id = reader.GetInt32("id");
                    string nome = reader.GetString("nome");
                    string telefone = reader.GetString("telefone");
                    string email = reader.GetString("email");
                    cliente = new Cliente(id, nome, telefone, email);

                }
                return cliente;

            }
        }
        public static int Inserir(Cliente cliente)
        {
            string sql = "INSERT INTO `cliente`(`nome`,`telefone`,`email`) VALUES (@Nome, @Telefone, @Email)";
            using (var cmd = new MySqlCommand(sql))
            {
                cmd.Parameters.AddWithValue("@Nome", cliente.Nome);
                cmd.Parameters.AddWithValue("@Telefone", cliente.Telefone);
                cmd.Parameters.AddWithValue("@Email", cliente.Email);

                return Banco.executeCommand(cmd);

            }
        }

        public static List<Cliente> ListarTodos()
        {
            string sql = "SELECT * FROM `cliente` ORDER BY `id` ASC;";

            using (var cmd = new MySqlCommand(sql))
            {
                MySqlDataReader leitor = Banco.executeReader(cmd);
                List<Cliente> clientes = new List<Cliente>();
                while (leitor.Read())
                {
                    int id = leitor.GetInt32("id");
                    string nome = leitor.GetString("nome");
                    string telefone = leitor.GetString("telefone");
                    string email = leitor.GetString("email");
                    var cliente = new Cliente(id, nome, telefone, email);
                    clientes.Add(cliente);
                }

                return clientes;

            }
        }
    }
}