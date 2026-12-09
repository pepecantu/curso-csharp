using System;
using System.Security.Cryptography.X509Certificates;


// Tupla Lista de variables que regularmente pueden ser de distinto tipo
namespace Tuplas
{
    class Program
    {
        static void Main(string[] args)
        {
            // No requiere tener una clase

            (int id, string name) product = (1, "cerveza stout");
            Console.WriteLine(($"{product.id} {product.name}"));

            // A diferencia de los tipos anónimos las tuplas si se pueden editar
            product.name = "Cereza porter";
            Console.WriteLine($"{product.id} {product.name}");

            // También se pueden crear tuplas con la palabra var y nombre de la variable sin especificar el tipo de dato
            var person = (1, "José", 70);

            // Para acceder a los elementos que no tienen un nombre se utiliza el (.) person. automáticamente aparecen los Item a elegir Item 1, Item2
            Console.WriteLine($"persona {person.Item3}");

            // se pueden crear arreglos de tuplas
            var people = new[]
            {
                (1, "José"),
                (2, "Pedro"),
                (3, "Juan")
            };
            foreach (var p in people)
            {
                Console.WriteLine($"{p.Item1} {p.Item2}");
            }

            // También se pueden especificar el tipo y el nombre
            (int id, string name)[] people2 = new[]

            {
                (4, "Neyzme"),
                (5, "Sandra"),
                (6, "Changel")
            };
            foreach (var p in people2)
            {
                Console.WriteLine($"{p.id} {p.name}");
            }

            var cityInfo = getLocationCDMX();
            Console.WriteLine($"lat: {cityInfo.lat} long: {cityInfo.lng} nombre: {cityInfo.name}");

            // para ignorar variables y obtener solamente una variable ejemplo lng, se ignoran con un (_)
            var (_, lng, _) = getLocationCDMX();
            Console.WriteLine(lng);
        }
            
        public static (float lat, float lng, string name) getLocationCDMX()
        {
            float lat = 19.12121f;
            float lng = -99.191212f;
            string name = "CDMX";

            return (lat, lng, name);
        
        }
    }
}

