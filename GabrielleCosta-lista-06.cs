// Disciplina: Laboratório de algoritmos;
// Professor: Emerson Mistico;
// Título: Lista 06 - Desenvolver programa em C# que implemente um sistema de login com o uso de matriz.
// Descrição: O programa deve permitir que somente três usuários predefinidos tenham acesso. O programa deve continuar solicitando o login até que um usuário válido faça o login com sucesso.
// Data atual: 04/11/2025

using System;

public class Login
{
    //Variaveis
    private const bool OcultarSenha = true;

    //Matriz de usuários
    private static readonly string[,] usuarios = new string[,]
    {
        { "admin", "1234" },
        { "admin1", "4321" },
        { "admin2", "admin" }
    };

    public static void Main(string[] args)
    {
        bool loginRealizado = false;
        while (!loginRealizado)
        {
            Console.Write("Digite o nome de usuário: ");
            var nomeUsuario = Console.ReadLine();
            Console.Write("Digite a senha: ");
            string senha = OcultarSenha ? LerSenha() : Console.ReadLine();
            loginRealizado = VerificarLogin (nomeUsuario, senha);
            if (loginRealizado)
            {
                Console.WriteLine("Login bem-sucedido!");
            }
            else
            {
                Console.WriteLine("Nome de usuário ou senha incorretos. Tente novamente.");
            }
        }
    }
    private static bool VerificarLogin(string nomeUsuario, string senha)
    {
        for (int i = 0; i < usuarios.GetLength(0); i++)
        {
            if (usuarios[i, 0] == nomeUsuario && usuarios[i, 1] == senha)
            {
                return true;
            }
        }
        return false;
    }
    private static string LerSenha()
    {
        string senha = string.Empty;
        ConsoleKeyInfo teclaInfo;
        do
        {
            teclaInfo = Console.ReadKey(true);
            if (teclaInfo.Key != ConsoleKey.Backspace && teclaInfo.Key != ConsoleKey.Enter)
            {
                senha += teclaInfo.KeyChar;
                Console.Write("*");
            }
            else if (teclaInfo.Key == ConsoleKey.Backspace && senha.Length > 0)
            {
                senha = senha.Substring(0, senha.Length - 1);
                Console.Write("\b \b");
            }
        } while (teclaInfo.Key != ConsoleKey.Enter);
        Console.WriteLine();
        return senha;
    }
}
