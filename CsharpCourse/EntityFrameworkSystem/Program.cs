using BD;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace EntityFrameworkSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            DbContextOptionsBuilder<CsharpDbContext> optionsBuilder =
                new DbContextOptionsBuilder<CsharpDbContext>();
            optionsBuilder.UseSqlServer("Server=jac\\SQLEXPRESS;Trusted_Connection=True;");

            bool again = true;
            int op = 0;

            do
            {
                ShowMenu();
                Console.WriteLine("Elige una opción:");
                // Corregido: TryParse evita que el programa se caiga si no se escribe un número
                if (!int.TryParse(Console.ReadLine(), out op))
                {
                    Console.WriteLine("La opción debe ser un número.");
                    continue;
                }

                switch (op)
                {
                    case 1:
                        Show(optionsBuilder);
                        break;
                    case 2:
                        Add(optionsBuilder);
                        break;
                    case 3:
                        Edit(optionsBuilder);
                        break;
                    case 4:
                        Delete(optionsBuilder);
                        break;
                    case 5:
                        again = false;
                        break;

                }
            }while (again);
        }

        public static void Show(DbContextOptionsBuilder<CsharpDbContext> optionsBuilder)
        {
            Console.Clear();
            Console.WriteLine("Cervezas de la base de datos");
            using (var Context = new CsharpDbContext(optionsBuilder.Options))
            {
                List<Beer> beers = (from b in Context.Beers
                                     //where b.BrandId == 2
                                     orderby b.Name
                                    select b).Include(b=>b.Brand).ToList();
                foreach (var beer in beers)
                {
                    Console.WriteLine($"{beer.Id} {beer.Name} {beer.Brand.Name}");
                }
            }
        }

        public static void Add(DbContextOptionsBuilder<CsharpDbContext> optionsBuilder)
        {
            Console.Clear();
            Console.WriteLine("Agregar nueva cerveza");
            Console.WriteLine("Escribe el nombre:");
            string name = Console.ReadLine();
            Console.WriteLine("Escribe el id de la marca");
            // Corregido: TryParse evita que el programa se caiga si no se escribe un número
            if (!int.TryParse(Console.ReadLine(), out int brandId))
            {
                Console.WriteLine("El id de la marca debe ser un número.");
                return;
            }
            using (var context = new CsharpDbContext(optionsBuilder.Options))
            {
                // Corregido: se valida que la marca exista para evitar el error de llave foránea al guardar
                if (context.Brands.Find(brandId) == null)
                {
                    Console.WriteLine("La marca no existe");
                    return;
                }
                Beer beer = new Beer()
                {
                    Name = name,
                    BrandId = brandId
                };
                context.Add(beer);
                context.SaveChanges();
            }

        }

        public static void Edit(DbContextOptionsBuilder<CsharpDbContext> optionsBuilder)
        {
            Console.Clear();
            Show(optionsBuilder);
            Console.WriteLine("Editar ceveza");
            Console.WriteLine("Escribe el id de tu cerveza a editar");
            // Corregido: TryParse evita que el programa se caiga si no se escribe un número
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("El id debe ser un número.");
                return;
            }
            using (var context = new CsharpDbContext(optionsBuilder.Options))
            {
                Beer beer = context.Beers.Find(id);
                if(beer != null)
                {
                    Console.WriteLine("Escribe el nombre");
                    string name = Console.ReadLine();
                    Console.WriteLine("Escribe el id de la marca");
                    // Corregido: TryParse evita que el programa se caiga si no se escribe un número
                    if (!int.TryParse(Console.ReadLine(), out int brandId))
                    {
                        Console.WriteLine("El id de la marca debe ser un número.");
                        return;
                    }
                    // Corregido: se valida que la marca exista para evitar el error de llave foránea al guardar
                    if (context.Brands.Find(brandId) == null)
                    {
                        Console.WriteLine("La marca no existe");
                        return;
                    }
                    beer.Name = name;
                    beer.BrandId = brandId;
                    context.Entry(beer).State = EntityState.Modified;
                    context.SaveChanges();
                }
                else
                {
                    Console.WriteLine("Cerveza no existe");
                }
            }
        }

        public static void Delete(DbContextOptionsBuilder<CsharpDbContext> optionsBuilder)
        {
            Console.Clear();
            Show(optionsBuilder);
            Console.WriteLine("Eliminar cerveza");
            Console.WriteLine("Escribe el id de la cerveza a eliminar:");
            // Corregido: TryParse evita que el programa se caiga si no se escribe un número
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("El id debe ser un número.");
                return;
            }

            using (var context = new CsharpDbContext(optionsBuilder.Options))
            {
                Beer beer = context.Beers.Find(id);
                if (beer != null)
                {
                    context.Beers.Remove(beer);
                    context.SaveChanges();
                }
                else
                {
                    Console.WriteLine("Cerveza no existe");
                }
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
    }
}