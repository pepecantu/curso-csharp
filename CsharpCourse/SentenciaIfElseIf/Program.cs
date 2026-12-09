using System;

namespace SentenciaIfElseIf
{
    class Program
    {
        static void Main(string[] args)
        {
            bool areYouHungry = true;
            bool youHavveMoney = true;

            if (areYouHungry && youHavveMoney && IsOpenRestautant("Lonches pepe", 8))
            {
                Console.WriteLine("come");
            }
            else
            {
                Console.WriteLine("No comes");
            }

            static bool  IsOpenRestautant(string name, int hour = 0)
            {
                if (name == "Lonches pepe" && hour > 8 && hour < 23)
                {
                    return true;
                }
                else if (name == "Restaurant 24 horas")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
    }
}
