using prjPadaria.Models;

namespace prjPadaria
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //Usuario user = new Usuario("Luan", "email@email.com.br", "luan123", 1)
            //Usuario? userBanco = Usuario.BuscaPorEmail("email@email.com.br");

            Console.WriteLine("Digite o seu email: ");
            string email = Console.ReadLine();

            Console.WriteLine("Digite o seu email: ");
            string senha = Console.ReadLine();

            try
            {

                Usuario userLogin = Usuario.Autenticar(email, senha);

                if (userLogin != null)
                {
                    Console.WriteLine($"Seja bem-vindo, {userLogin} ");
                    Console.WriteLine($"Seu nivel de aceso é {userLogin.PerfilAcesso}")
                }
            }






        }
    }

}
