using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace prjPadaria
{
    public static class Banco
    {
        private static string stringConexao = "Server=10.91.45.49;port=3306;Database=db_padaria;Uid=admin;pwd=123";
        public static int executeCommand(MySqlCommand command)
        {

            using (var conexao = new MySqlConnection(stringConexao))
            {

                command.Connection = conexao;

                try
                {

                    conexao.Open();

                    return command.ExecuteNonQuery();
                }
                catch (MySqlException e)
                {
                    Console.WriteLine($"Erro de banco de dados {e.Message}");
                    return -1;
                }

            }

        }

        public static MySqlDataReader executeReader(MySqlCommand command)
        {
            var conexao = new MySqlConnection(stringConexao);
            command.Connection = conexao;

            try
            {
                conexao.Open();
                return command.ExecuteReader(CommandBehavior.CloseConnection);

            }
            catch (MySqlException e)
            {
                Console.WriteLine("Erro de banco de dados: {e.Message} ");

                conexao.Close();

                throw;
            }
        }
    }
}
