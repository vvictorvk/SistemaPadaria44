using MySqlConnector;

namespace prjPadaria.Models
{
    internal class PerfilAcesso
    {
        private int id;
        private string nome;
        private string descricao;

        public PerfilAcesso(int id, string nome, string descricao)
        {
            this.id = id;
            this.nome = nome;
            this.descricao = descricao;
        }

        public object? Id { get; private set; }
        public object? Nome { get; private set; }
        public object? Descricao { get; private set; }

        public static int Atualizar(PerfilAcesso perfil)
    {
        string sql = "UPDATE `perfilacesso` SET `nome` =@Nome, `descricao`=@Descricao  WHERE `Id` = @Id;";

        using (var cmd = new MySqlCommand(sql))
        {
            cmd.Parameters.AddWithValue("@Id", perfil.Id);
            cmd.Parameters.AddWithValue("@Nome", perfil.Nome);
            cmd.Parameters.AddWithValue("@Descricao", perfil.Descricao);
            return Banco.executeCommand(cmd);
        }
    }
    public static int Inserir(PerfilAcesso perfil)
    {
        string sql = "INSERT INTO `perfilacesso`(`nome`,`descricao`) VALUES (@Nome, @Descricao)";
        using (var cmd = new MySqlCommand(sql))
        {
            cmd.Parameters.AddWithValue("@Nome", perfil.Nome);
            cmd.Parameters.AddWithValue("@Descricao", perfil.Descricao);


            return Banco.executeCommand(cmd);

        }
    }
    public static List<PerfilAcesso> Listar()
    {
        string sql = "SELECT * FROM `perfilacesso` ORDER BY `id` ASC;";

        using (var cmd = new MySqlCommand(sql))
        {
            MySqlDataReader leitor = Banco.executeReader(cmd);
            List<PerfilAcesso> perfilstipos = new List<PerfilAcesso>();
            while (leitor.Read())
            {
                int id = leitor.GetInt32("id");
                string nome = leitor.GetString("nome");
                string descricao = leitor.GetString("descricao");

                var perfilstipo = new PerfilAcesso(id, nome, descricao);
                perfilstipos.Add(perfilstipo);
            }

            return perfilstipos;

        }
    }
    public static PerfilAcesso? ListarPorId(int Id)
    {
        string sql = "SELECT * FROM `perfilacesso` WHERE `id` = @Id";
        using (var cmd = new MySqlCommand(sql))
        {
            cmd.Parameters.AddWithValue("@Id", Id);
            MySqlDataReader reader = Banco.executeReader(cmd);
            PerfilAcesso perfilacesso = null;
            while (reader.Read())
            {
                int id = reader.GetInt32("id");
                string nome = reader.GetString("nome");
                string descricao = reader.GetString("descricao");
                perfilacesso = new PerfilAcesso(id, nome, descricao);

            }
            return perfilacesso;

        }
    }
    }
}