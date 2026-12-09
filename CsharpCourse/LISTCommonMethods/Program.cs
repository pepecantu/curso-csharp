using System;

namespace LISTCommonMethods
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>()
            {
                4, 3, 5, 19
            };
            Show(numbers);

            // Insert Inserta un nuevo número en la lista
            numbers.Insert(1, 6);

            Show(numbers);

            // Contains indica si existe el número deseado en la lista
            if (numbers.Contains(19))
                Console.WriteLine("existe");
            else
                Console.WriteLine("no existe");

            // IndexOf indica la posoción del número deseado si es que existe si no existe regresa un -1
            int pos = numbers.IndexOf(19);
            Console.WriteLine(pos);

            // sort organiza u ordena una lista la 
            numbers.Sort();
            Show(numbers);

            // El tipo de dato string es inmutable en sus métodos
            string name = "José";
            name.ToUpper(); // Forma equivocada para modificar el string
            Console.WriteLine(name);  // regresa José no hace el cambio
            name = name.ToUpper();   // forma CORRECTA para modificar el sring ya que es inmable
            Console.WriteLine(name); // regresa JOSË correctamente con el cambío a mayúsculas

            // Add Range agrega una nueva Lista

            numbers.AddRange(new List<int>()
            {
                200, 300, 400
            });
            Show(numbers);

            // Agregando una nueva lista de otra utilizando una variable var numbers2, no queda ordenada
            var numbers2 = new List<int>()
            {
                300, 200, 400
            };
            numbers.AddRange(numbers2);

            Show(numbers); // Se debe mostrar numbers no numbers2 para que quede dentro de la lista

            // agregando una nueva lista indepandiente no queda ordenada
            var numbers3 = new List<int>()
            {
                700, 600, 500
            };
            numbers.AddRange(numbers3);
            Show(numbers3); // Se debe mostrar numbers2 no numbers para que quede independiente
        }

        public static void Show(List<int> numbers)
        {
            Console.WriteLine("--- Numeros ---");
            foreach (var n in numbers)
            {
                Console.WriteLine(n);
            }
        }
    }
}