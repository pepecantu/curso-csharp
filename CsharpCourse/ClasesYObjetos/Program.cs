using System;
using System.Data.SqlTypes;

namespace ClasesYObjetos
{
    class Program
    {
        static void Main(string[] args)
        {
            /* Creación de objetos, se cre con el mismo nombre de la clase Sale y se crea una variable sale1 a la cual se le asignan los valores
               deseados de los parámetros del Constructor entre ( ) */

            Sale sale1 = new Sale(100, DateTime.Now); 
            Sale sale2 = new Sale(200, DateTime.Now);

            // Invocando al método GetInfo que contiene la información y se asigna utilizando la variable del objeto (sale1.Getinfo());
            Console.WriteLine(sale1.GetInfo());
            Console.WriteLine(sale2.GetInfo());
        }
    }

    class Sale
    {
        // Las propiedades de la clase
        int total;
        DateTime date;

        // Constructor prublic Nombre del Constructor igual a la Clase entre ( ) los parámetros y no regresa nada
        public Sale(int total, DateTime date)
        {
            // los parámetros se le asignan a las propiedades usando las propiedades como varialbes con this.propiedad = parámetro que se llaman igual
            this.total = total; // total color blanco es la propiedad y total color azul es el parámetro entre ( ) asignado al total de la propiedad
            this.date = date;
        }

        // Método primero se le asinga el tipo de dato y es nombrado GetInfo()  
        public string GetInfo()
        {
            // Regfresando la información de los atributos con return y en el formato deseado
            return total + " " + date.ToLongDateString();
        }
    }
}
