using System;

namespace NomeESobrenome;

class Program
{
    static void Main()
    {
        Console.WriteLine("Por favor, insira primeiro seu nome e depois seu sobrenome.\n");
        Console.Write("Insira seu nome: ");
        string nome = Console.ReadLine();

        Console.Write("Insira seu sobrenome: ");
        string sobrenome = Console.ReadLine();

        string nomeConcatenado = $"{nome} {sobrenome}";



        if ((!string.IsNullOrWhiteSpace(nome) && !string.IsNullOrWhiteSpace(sobrenome)))
        {

            Console.Write("\nNome completo do usuário é: ");
            Console.Write(nomeConcatenado + "\n");
        }
        else
        {
            Console.WriteLine("\nVocê não preencheu todos os campos exigidos!");
        }
    }
}