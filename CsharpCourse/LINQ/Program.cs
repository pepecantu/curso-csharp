using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;


// LINQ es una forma de programar declarariva: Permite trabajar con colecciones: Arreglos, Lista de objetos, BD's, .xml, etc como si se tratara de SQL
namespace LINQ
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Beer> beers = new List<Beer>()
            {
                new Beer()
                {
                  Name = "Corona", Country = "México"
                },
                new Beer()
                {
                    Name = "Delirium", Country = "Bélgica"
                },
                new Beer()
                {
                    Name = "Erdinger", Country = "Alemania"
                }
            };
                // Recorriedo las cervezas

                foreach (var beer in beers)
                Console.WriteLine(beer);

            Console.WriteLine("---------------------");

            // Select: Hace la selección de ciertos o todos los elementos de nuestra lista
            // Seleccionando todos los elementos
            var beersName = from b in beers
                            select new
                            {
                                Name = b.Name,
                                Letters = b.Name.Length,
                                Fixed = 1
                            };
            foreach(var beer in beersName)
                Console.WriteLine($"{beer.Name} {beer.Letters} {beer.Fixed}");

            Console.WriteLine("---------------------");

            // Selecionando´por name
            var beersNameReal = from b in beersName
                                select new
                                {
                                    Name = b.Name,
                                };
            foreach(var beer in beersNameReal)
                Console.WriteLine(beer.Name);

            Console.WriteLine("---------------------");

            // Seleccionando por Coutry con where y or
            var beersMéxico = from b in beers
                              where b.Country == "México"
                              || b.Country == "Alemania"
                              select b;
            foreach(var beer in beersMéxico)
                Console.WriteLine(beer);

            Console.WriteLine("---------------------");

            // seleccionando por orderby en forma ascendente
            var beersOrders = from b in beers
                             orderby b.Country  ascending                           
                             select b;
            foreach (var beer in beersOrders)
                Console.WriteLine(beer);
        }
    }

    public class Beer
    {
        public string Name { get; set; }
        public string Country { get; set; }
            
        // Se sobreescribe para ponerle un formato de retorno
        public override string ToString()
        {
            return $"Nombre: {Name} País: {Country}";
        }
    }   
}
