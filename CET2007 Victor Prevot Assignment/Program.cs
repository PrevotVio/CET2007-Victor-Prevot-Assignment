using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Trooper rex = new Trooper(1, "Commander Rex", true, 120, 18, 12);

            Console.WriteLine($"Rex's health: {rex.Health}");
            rex.TakeDamage(30);
            Console.WriteLine($"Rex's health: {rex.Health}");
            rex.TakeDamage(30);
            Console.WriteLine($"Rex's health: {rex.Health}");
            rex.TakeDamage(130);
            Console.WriteLine($"Rex's health: {rex.Health}");
            Console.ReadKey();
        }
    }
}
