using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace prjPadaria.models
{
    public class Marca
    {
        public Marca(int id, string nome)
        {
            Id = id;
            Nome = nome;
        }

        public Marca(string nome)
        {
            Nome = nome;
        }

        public int Id { get; set; }
        public string Nome { get; set; }

        public static int Inserir(Marca marca)
        {
            string sql = "INSERT INTO `marca` (`Nome`) VALUES (@Nome);";

            using (var cmd = new MySqlCommand(sql))
            {
                cmd.Parameters.AddWithValue("@Nome", marca.Nome);

                return Banco.executeCommand(cmd);
            }
        }

        public static int Atualizar(Marca marca)
        {
            string sql = "UPDATE `marca` SET `nome` =@Nome  WHERE `Id` = @Id;";

            using (var cmd = new MySqlCommand(sql))
            {
                cmd.Parameters.AddWithValue("@Id", marca.Id);
                cmd.Parameters.AddWithValue("@Nome", marca.Nome);
                return Banco.executeCommand(cmd);
            }
        }

        public static List<Marca> Listar()
        {
            string sql = "SELECT * FROM `marca` ORDER BY `id` ASC;";

            using (var cmd = new MySqlCommand(sql))
            {
                MySqlDataReader leitor = Banco.executeReader(cmd);
                List<Marca> marcas = new List<Marca>();
                while (leitor.Read())
                {
                    int id = leitor.GetInt32("id");
                    string nome = leitor.GetString("nome");

                    var marca = new Marca(id, nome);
                    marcas.Add(marca);
                }

                return marcas;

            }
        }
        public static Marca? ListarPorId(int Id)
        {
            string sql = "SELECT * FROM `Marca` WHERE `id` = @Id";
            using (var cmd = new MySqlCommand(sql))
            {
                cmd.Parameters.AddWithValue("@Id", Id);
                MySqlDataReader reader = Banco.executeReader(cmd);
                Marca marca = null;
                while (reader.Read())
                {
                    int id = reader.GetInt32("id");
                    string nome = reader.GetString("nome");

                    marca = new Marca(id, nome);

                }
                return marca;

            }
        }
    }
}