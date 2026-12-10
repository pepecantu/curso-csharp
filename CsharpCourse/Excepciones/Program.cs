using System;
using System.IO;

namespace Excepciones
{
    class program
    {
               
        //Leyendo un archivo .txt sin clase
        static void Main(string[] args)
        
            // Ejecutando las excepciones con try y catch
        {
            try
            {
                string content = File.ReadAllText(@"D:\Archivos\HdeLeon\pato.txt");
                Console.WriteLine(content);

                string content2 = File.ReadAllText(@"D:\Archivos\HdeLeon\patito.txt");
                Console.WriteLine(content2);

                throw new Exception("Ocurrió algo raro");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine("El archivo no existe");
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Aquí se ejecuta el string pase lo que pase, exista o no la excepción porque esta dentro de finally");
            }

            Console.WriteLine("Y aquí se sigue ejecutando");            
        }
    }
}

