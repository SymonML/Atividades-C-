using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        int hora, seg;
        
        Console.WriteLine ("Digite as horas que deseja converter em segundos:");
        hora = Convert.ToInt32(Console.ReadLine());
        
        seg = hora * 3600;
        Console.WriteLine ($"As horas convertidas em segundo e {seg}");

    }
}
