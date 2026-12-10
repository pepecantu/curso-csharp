using System;

namespace ExcepcionesPersonalizadas
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Beer beer = new Beer()
                {
                    Name = "London Porter",
                    //Brand = "Fuller's"
                };

                Console.WriteLine(beer);
            }catch(InvalidBeerException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    public class InvalidBeerException : Exception
    {
        public InvalidBeerException() : 
            base("La cerveza no tiene marca, por lo cual es invalida")
        {

        }
    }

    class Beer
    {
        public string Name { get; set; }
        public string Brand { get; set; }

        // Sobreescribir para tener otro formato distinto al default
        public override string ToString()
        {
            if (Name == null || Brand == null)
                throw new InvalidBeerException();

            return $"Cerveza: {Name}, Marca: {Brand} ";
        }
    }
}

