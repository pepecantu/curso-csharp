using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Globalization;

namespace BaseDeDatos
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                BeerDB beerDB = new BeerDB(@"jac\SQLEXPRESS", "CsharpDB");
                bool again = true;
                int op = 0;

                do
                {
                    ShowMenu();
                    Console.WriteLine("Elige una opción: ");
                    // Corregido: TryParse evita que el programa se caiga si no se escribe un número
                    if (!int.TryParse(Console.ReadLine(), out op))
                    {
                        Console.WriteLine("La opción debe ser un número.");
                        continue;
                    }

                    switch (op)
                    {
                        case 1:
                            Show(beerDB);
                            break;
                        case 2:
                            Add(beerDB);
                            break;
                        case 3:
                            Edit(beerDB);
                            break;
                        case 4:
                            Delete(beerDB);
                            break;
                        case 5:
                            again = false;
                            break;
                    }

                } while (again);                

            }catch (SqlException ex)
            {
                Console.WriteLine("No pudimos conectarnos");
            }            
        }

        public static void ShowMenu()
        {
            Console.WriteLine("\n-----------Menu----------");
            Console.WriteLine("1.- Mostrar");
            Console.WriteLine("2.- Agregar");
            Console.WriteLine("3.- Editar");
            Console.WriteLine("4.- Eliminar");
            Console.WriteLine("5.- Salir");
        }

        public static void Show(BeerDB beerDB)
        {
            Console.Clear();
            Console.WriteLine("Cervezas de la base de datos");
            List<Beer> beers = beerDB.GetAll();

            foreach (var beer in beers)
            {
                Console.WriteLine($"id: {beer.Id} Nombre: {beer.Name}");
            }
        }

        public static void Add(BeerDB beerDB)
        {
            Console.Clear();
            Console.WriteLine("Agregar nueva cerveza");
            Console.WriteLine("Escribe el nombre:");
            string name = Console.ReadLine();
            Console.WriteLine("Escribe el id de la marca:");
            // Corregido: TryParse evita que el programa se caiga si no se escribe un número
            if (!int.TryParse(Console.ReadLine(), out int brandId))
            {
                Console.WriteLine("El id de la marca debe ser un número.");
                return;
            }
            // Corregido: se valida que la marca exista para evitar el error de llave foránea al guardar
            if (!beerDB.BrandExists(brandId))
            {
                Console.WriteLine("La marca no existe");
                return;
            }
            Beer beer = new Beer(name, brandId);
            beerDB.Add(beer);
        }   

        public static void Edit(BeerDB beerDB)
        {
            Console.Clear();
            Show(beerDB);
            Console.WriteLine("Editar Cerveza");
            Console.WriteLine("Escribe el id (número) de tu cerveza a editar: ");
            // Corregido: TryParse evita que el programa se caiga si no se escribe un número
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("El id debe ser un número.");
                return;
            }

            Beer beer = beerDB.Get(id);
            if (beer != null)
            {
                Console.WriteLine("Escribe el nombre: ");
                string name = Console.ReadLine();
                Console.WriteLine("Escribe el id de la marca");
                // Corregido: TryParse evita que el programa se caiga si no se escribe un número
                if (!int.TryParse(Console.ReadLine(), out int brandId))
                {
                    Console.WriteLine("El id de la marca debe ser un número.");
                    return;
                }

                // Corregido: se valida que la marca exista para evitar el error de llave foránea al guardar
                if (!beerDB.BrandExists(brandId))
                {
                    Console.WriteLine("La marca no existe");
                    return;
                }
                beer.Name = name;
                beer.BrandId = brandId;
                beerDB.Edit(beer);
            }
            else
            {
                Console.WriteLine("La cerveza no existe");
            }
        }

        public static void Delete(BeerDB beerDB)
        {
            Console.Clear();
            Show(beerDB);
            Console.WriteLine("Eliminar Cerveza");
            Console.WriteLine("Escribe el id (número) de tu cerveza a eliminar: ");
            // Corregido: TryParse evita que el programa se caiga si no se escribe un número
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("El id debe ser un número.");
                return;
            }

            Beer beer = beerDB.Get(id);
            if (beer != null)
            {
                beerDB.Delete(id);
            }
            else
            {
                Console.WriteLine("La cerveza no existe");
            }
        }
    }
}


