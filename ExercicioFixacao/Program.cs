using System;

namespace ExercicioFixacao
{  
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Testando o Exercício de Fixação ---\n");

            Conta contaDaAna = new Conta("Ana");
            Console.WriteLine($"Cliente: {contaDaAna.Cliente}");
            Console.WriteLine($"Saldo Inicial (Padrão): R$ {contaDaAna.Saldo:F2}");
 
            Console.WriteLine("\n-----------------------------------\n");

            Conta contaDoCarlos = new Conta("Carlos", 150.50);
            Console.WriteLine($"Cliente: {contaDoCarlos.Cliente}");
            Console.WriteLine($"Saldo Inicial (Informado): R$ {contaDoCarlos.Saldo:F2}");

            Console.ReadKey();
        }
    }
}