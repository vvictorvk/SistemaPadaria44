using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using MySqlConnector;

namespace prjPadaria
{
    public static class _Banco
    {
        private static string stringConexao = "Server=10.91.45.49;port=3366;Database=db_padaria;Uidadmin;pwd=123";

        public static void ConectarTestar()
        {
            using (var conexao = new MySqlConnection(stringConexao))
            {
                try
                {
                    Console.WriteLine("Testa conectar ao MariaDB");
                    conexao.Open();

                    Console.WriteLine("Conexão bem sucedida!!");

                    using (var comandoSQL = new MySqlCommand("SELECT VERSION();", conexao))
                    {
                        string version = comandoSQL.ExecuteScalar().ToString();
                        Console.WriteLine($"Versão do banco de dados: {version}");

                    }
                }
                catch (Exception ex) 
                {
                    Console.WriteLine("Erro ao conectar");
                    Console.WriteLine(ex.Message);

                }   
            
            
            }


        }

    }
}
