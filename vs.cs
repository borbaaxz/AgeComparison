using System;

namespace AgeComparison
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Digite a idade do primeiro aluno:");
            string input1 = Console.ReadLine();
            
            Console.WriteLine("Digite a idade do segundo aluno:");
            string input2 = Console.ReadLine();
            
            if (int.TryParse(input1, out int age1) && int.TryParse(input2, out int age2))
            {
                if (age1 > age2)
                {
                    Console.WriteLine($"O primeiro aluno é o mais velho com {age1} anos.");
                    Console.WriteLine($"O segundo aluno é o mais novo com {age2} anos.");
                }
                else if (age2 > age1)
                {
                    Console.WriteLine($"O segundo aluno é o mais velho com {age2} anos.");
                    Console.WriteLine($"O primeiro aluno é o mais novo com {age1} anos.");
                }
                else
                {
                    Console.WriteLine($"Ambos os alunos têm a mesma idade: {age1} anos.");
                }
            }
            else
            {
                Console.WriteLine("Erro: Digite apenas números válidos!");
            }
            
            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}