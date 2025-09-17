using System;

class Program
{
    static void Main()
    {
        // Ler a largura do retângulo
        Console.Write("Digite a largura do retângulo: ");
        double largura = Convert.ToDouble(Console.ReadLine());

        // Ler a altura do retângulo
        Console.Write("Digite a altura do retângulo: ");
        double altura = Convert.ToDouble(Console.ReadLine());

        // Calcular o perímetro
        double perimetro = 2 * (largura + altura);

        // Exibir o resultado
        Console.WriteLine($"O perímetro do retângulo é {perimetro:F2}");
    }   }