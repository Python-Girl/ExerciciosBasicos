using System;

class Program
{
    static void Main()
    {
        // 1. Tabuada
        Console.Write("Digite um número para ver a tabuada: ");
        int num = int.Parse(Console.ReadLine());

        Console.WriteLine("\nTabuada:");
        for (int i = 0; i <= 10; i++)
        {
            Console.WriteLine($"{num} x {i} = {num * i}");
        }

        // 2. Múltiplos de 3 entre 0 e 100
        Console.WriteLine("\nMúltiplos de 3 entre 0 e 100:");
        for (int i = 0; i <= 100; i++)
        {
            if (i % 3 == 0)
            {
                Console.Write(i + " ");
            }
        }

        // 3. Fatoriais de 1 até 10
        Console.WriteLine("\n\nFatoriais de 1 até 10:");
        for (int i = 1; i <= 10; i++)
        {
            long fatorial = 1;

            for (int j = 1; j <= i; j++)
            {
                fatorial *= j;
            }

            Console.WriteLine($"{i}! = {fatorial}");
        }
    }
}