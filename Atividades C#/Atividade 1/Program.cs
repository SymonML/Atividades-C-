using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        float valor, subtotal, total = 0;
        string nome, decisao = "S";
        int quant;
        
        while (decisao.ToUpper() == "S") 
        {
            Console.WriteLine("Digite o nome do produto:");
            nome = Console.ReadLine();

            Console.WriteLine("Digite o valor do produto: ");
            valor = Convert.ToSingle(Console.ReadLine());

            Console.WriteLine("Digite a quantidade do produto: ");
            quant = Convert.ToInt32(Console.ReadLine());

            subtotal = valor * quant;
            total += subtotal; 

            Console.WriteLine("Você deseja adicionar mais um produto? Digite (S) para Sim e (N) para Não");
            decisao = Console.ReadLine();
        }

        Console.WriteLine($"O valor total da compra é: R$ {total:F2}");
    }
}

