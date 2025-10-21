namespace ConsoleApp1;

public class Class1
{
    
using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        float salario = 1518;
        float porcentagem = (salario * 0.1f) + salario;
        
        Console.WriteLine ("O salario minimo no brasil e: 1.518,00");
        Console.WriteLine ($"O salário com 10% adcionado será {porcentagem:C} ");
    }
}
}
