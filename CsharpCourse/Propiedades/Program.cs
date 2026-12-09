using System;
using System.Security.Principal;

namespace Propiedades
{
    class Program
    {
        static void Main(string[] args)
        {
            Sale mySale = new Sale(100, DateTime.Now);
            Console.WriteLine(mySale.Date);
        }
    }

    class Sale
    {
        private int total;
        private DateTime date;

        // Propiedades pueden ser públicas, Privadas, Las propiedades como Date, Total inician con una mayúscula
        public string Date
        {
            get // Accesor En esta propiedad sólo se puede obtener el date ya que no tiene el accesor que permite editar que es set.
            {
                // Método que regresa algo con return
                return date.ToLongDateString();
            }
        }

        // Propiedad Total con los 2 Accesors get y set
        public int Total
        {
            get // Permite obtener la propiedad total
            {
                return total;
            }
            set // Accesor que permite editar
            {
                // Sentencia if para asignar valores y protegier que si el valor asignado es menor a 0 ponga 0 si no ponga la canidad propuesta
                if (value < 0)
                    value = 0;
                total = value;
            }
        }

        // Constructor
        public Sale (int total, DateTime date)
        {
            this.total = total;
            this.date = date;
        }
    }
}
