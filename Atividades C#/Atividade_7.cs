using System;
public class HelloWorld
{
    public static void Main(string[] args)
    {
        float area, altura;
        float perimetro;
        
        Console.WriteLine ("Digite o valor da área do retangulo: ");
        area = Convert.ToSingle(Console.ReadLine());
        Console.WriteLine ("Digite o valor da altura do retangulo: ");
        altura = Convert.ToSingle(Console.ReadLine());
        
        perimetro = 2 * (area + altura);
        
        Console.WriteLine ($"O perimetro e {perimetro} ");
        
    }
}
