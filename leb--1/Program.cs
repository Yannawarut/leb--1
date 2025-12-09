using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace leb__1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //---------------------------------------------------------------
            Console.WriteLine("How old are you");
            string ageInput = Console.ReadLine();
            try
            {
                int age = Int32.Parse(ageInput);
                int birthYear = 2025 - age;
                Console.WriteLine("Oh, " + ageInput
                     + " so you birth year is " + birthYear);
                if (birthYear <= 1980)
                {
                    Console.WriteLine("you Generation X");
                }
                else if (birthYear <= 1996)
                {
                    Console.WriteLine("you Generation Y");
                }
                else if (birthYear <= 2012)
                {
                    Console.WriteLine("you Generation Z");
                }
                else
                {
                    Console.WriteLine("you Generation Alpha");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("you input wrong number. ");
            }
        }
    }
}
