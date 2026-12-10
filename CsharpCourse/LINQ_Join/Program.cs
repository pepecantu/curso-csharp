using System;
using System.Security.Cryptography.X509Certificates;
using System.Collections.Generic;


//LIN!_Join es para unir 2 colecciones de información Data, tablas, Arreglos, etc es como el INNER JOIN de SQL
namespace LINQ_Join
{
    class Program
    {
        static void Main(string[] args)
        {
            var beers = new List<Beer>()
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
                },
                new Beer()
                {
                     Name = "Minerva", Country = "México"
                }
            };

            var countries = new List<Country>()
            {
                new Country
                {
                    Name = "México", Continent = "América"
                },
                new Country
                {
                    Name = "Bélgica", Continent = "Europa"
                },
                new Country
                {
                    Name = "Alemania", Continent = "Europa"
                }
            };

            var beersWithContinent = from beer in beers
                                    join country in countries
                                    on beer.Country equals country.Name
                                    select new
                                    {
                                        Name = beer.Name,
                                        Country = beer.Country,
                                        Continent = country.Continent
                                    };
            foreach (var beer in beersWithContinent)
            {
                Console.WriteLine($"{beer.Name} {beer.Country} {beer.Continent}");
            }
        }

/* Vamos a tener  dos clases Beer y Country con sus listas para unirlas con el ptarón común* que las relaciona Por ejemplo:
   En la clase Beer tenemos  un Country y en la clase Country tenemos un Nombre por estos campos se hará la unión
   por medio de linq*/

    }
    public class Beer
    {
        public string Name { get; set; }

        public string Country { get; set; }
    }

    public class Country
    {
        public string Name { get; set; }

        public string Continent { get; set; }
    }

}
