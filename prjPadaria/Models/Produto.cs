using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace prjPadaria.models
{

    // 
    public class Produto
    {
        public Produto(int id, string nome, double preco, string categoria, int marcaId)
        {
            Id = id;
            Nome = nome;
            Preco = preco;
            Categoria = categoria;
            MarcaId = marcaId;
        }

        public Produto(string nome, double preco, string categoria, int marcaId)
        {
            Nome = nome;
            Preco = preco;
            Categoria = categoria;
            MarcaId = marcaId;
        }

        public int Id { get; set; }
        public string Nome { get; set; }

        public double Preco { get; set; }

        public string Categoria { get; set; }

        public int MarcaId { get; set; }

        public void AtualizarPreco(double novoPreco)
        {
            Preco = novoPreco;
        }
        public void AlterarCategoria(string novaCategoria)
        {
            Categoria = novaCategoria;
        }

        public static List<Produto> Listar()
        {
            string sql = "SELECT * FROM `Produto` ORDER BY `id` ASC;";

            using (var cmd = new MySqlCommand(sql))
            {
                MySqlDataReader leitor = Banco.executeReader(cmd);
                List<Produto> perfilstipos = new List<Produto>();
                while (leitor.Read())
                {
                    int id = leitor.GetInt32("id");
                    string nome = leitor.GetString("nome");
                    int preco = leitor.GetInt32("preco");
                    string categoria = leitor.GetString("categoria");
                    int marcaid = leitor.GetInt32("marcaid");
                    var perfilstipo = new Produto(id, nome, preco, categoria, marcaid);
                    perfilstipos.Add(perfilstipo);
                }

                return perfilstipos;

            }
        }
        public static int Atualizar(Produto perfil)
        {
            string sql = "UPDATE `Produto` SET `nome` =@Nome, `preco`=@Preco, `categoria`=@Categoria, `marcaid`=@MarcaId  WHERE `Id` = @Id;";

            using (var cmd = new MySqlCommand(sql))
            {
                cmd.Parameters.AddWithValue("@Id", perfil.Id);
                cmd.Parameters.AddWithValue("@Nome", perfil.Nome);
                cmd.Parameters.AddWithValue("@Preco", perfil.Preco);
                cmd.Parameters.AddWithValue("@Categoria", perfil.Categoria);
                cmd.Parameters.AddWithValue("@MarcaId", perfil.MarcaId);
                return Banco.executeCommand(cmd);
            }
        }
        public static Produto? ListarPorId(int Id)
        {
            string sql = "SELECT * FROM `Produto` WHERE `id` = @Id";
            using (var cmd = new MySqlCommand(sql))
            {
                cmd.Parameters.AddWithValue("@Id", Id);
                MySqlDataReader reader = Banco.executeReader(cmd);
                Produto Produto = null;
                while (reader.Read())
                {
                    int id = reader.GetInt32("id");
                    string nome = reader.GetString("nome");
                    int preco = reader.GetInt32("preco");
                    string categoria = reader.GetString("categoria");
                    int marcaid = reader.GetInt32("marcaid");
                    Produto = new Produto(id, nome, preco, categoria, marcaid);

                }
                return Produto;

            }
        }
        public static int Inserir(Produto perfil)
        {
            string sql = "INSERT INTO `Produto`(`nome`,`preco`,`categoria`,`marcaid`) VALUES (@Nome, @Preco, @Categoria, @MarcaID)";
            using (var cmd = new MySqlCommand(sql))
            {
                cmd.Parameters.AddWithValue("@Nome", perfil.Nome);
                cmd.Parameters.AddWithValue("@Preco", perfil.Preco);
                cmd.Parameters.AddWithValue("@Categoria", perfil.Categoria);
                cmd.Parameters.AddWithValue("@MarcaId", perfil.MarcaId);


                return Banco.executeCommand(cmd);

            }
        }
    }
}