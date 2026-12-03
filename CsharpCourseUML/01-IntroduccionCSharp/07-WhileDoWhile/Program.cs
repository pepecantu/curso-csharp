using System;

namespace While
{
    class Program
    {
        static void Main(string[] args)
        {
            int i = 0;

            while(i < 21)
            {
                Console.WriteLine("Iteración de i " + i);
                i++;
            }

            Console.WriteLine("\n------------------");

            int j = 0;
            int ultimoNumero = 10;

            while(j < 21)
            {
                if (j > 10)                    
                    break;

                Console.WriteLine("Iteración de j " + j);
                j++;                
            }

            Console.WriteLine($"---Iteración de j interumpida en: {ultimoNumero} por la condición if---\n");


            Console.WriteLine("---Iteracion de strings con while---");
            string[] friends = new string[6]
            {
                "Pancho",
                "Paco",
                "Ana",
                "Ruben",
                "Karla",
                "Luis"             
            };            
            
            int index = 0;
            
            while(index < friends.Length)
            {
                Console.WriteLine(friends[index]);
                index++;
            }

            Console.WriteLine("\n---Usando el do while para ejecutar de perdido una vez---");

            index = 0;

            do
            {
                Console.WriteLine(friends[index]);
                index++;

            } while (false); // Entra una vez y termina obligatoriamente


            
        }
    }
}
