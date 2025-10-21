using System;

public class Foda_se
{
    public static void Main(string[] args)
    {
        int idade, soma = 0;
        string sexo, resposta;
        
        do{
            for(int i = 1; i <= 5; i++){
                Console.WriteLine ("Digite sua idade");
                idade = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine ("Digite seu sexo");
                sexo = Console.ReadLine();
            
                if(sexo == "m"){
                    soma += idade;
                }
            }
                Console.WriteLine ($"A soma é: {soma}");
                
                Console.WriteLine ("Deseja reeiniciar o processo ?");
                resposta = Console.ReadLine();
                
        }while(resposta == "sim");
    }
}