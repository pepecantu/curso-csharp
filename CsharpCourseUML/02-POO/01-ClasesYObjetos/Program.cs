using System;

namespace ClasesYObjetos

{
    class Program
    {
        static void Main(string[] args)
        {
            // 3.- Objeto de la clase Sale nombre de la variable Sale1 = new Sale(Se asignan los valores de total y date)
            Sale sale1 = new Sale(100, DateTime.Now);
            Sale sale2 = new Sale(200, DateTime.Now);
            Console.WriteLine(sale1.GetInfo());  // 6.-Se utiliza el objeto Sale1 que invoca al método GetInfo y se muestra con Console.Write          
            Console.WriteLine(sale2.GetInfo()); // se pueden reutilizar los objetos.
        }
    }

    // 1.- Clase tipo Sale
    class Sale
    {
        // 4.- Campos/atributos son variables que pertenecen a la clase
        int total;
        DateTime date;

        // 5.- Método constructor llamado igual que la clase public Sale con los parámetros(int total, DateTime date)
        public Sale(int total, DateTime date)
        {

            this.total = total;
            this.date = date;
        }

        // 2.- Método que obtiene información de los atributos y los muestra con una estructura return
        public string GetInfo()
        {
            return total + " " + date.ToLongDateString();
        }      
        
    }
}

  