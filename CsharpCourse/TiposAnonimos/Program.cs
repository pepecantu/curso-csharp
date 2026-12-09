using System;
using System.Net.WebSockets;


// Desventaja de los tipos anónimos es que son sólo lectura no podemos modificar sus valores
namespace TiposAnonimos
{
    class Program
    {
        static void Main(string[] args)
        {
            var Jose = new
            {
                Name = "Jose",
                Country = "México"
            };

            Console.WriteLine($"{Jose.Name}{Jose.Country}");

            var beers = new[]
            {
                new {Name = "Red", Brand = "Delirium"},
                new {Name = "London ¨Porter", Brand = "Fullers"}
            };

            foreach (var b in beers)
            {
                Console.WriteLine($"cerveza {b.Name} {b.Brand}");
            }
        }
    }
}
