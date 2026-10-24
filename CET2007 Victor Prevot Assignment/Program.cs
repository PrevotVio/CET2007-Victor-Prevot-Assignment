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
            ForceWielder vader = new ForceWielder(2, "Darth Vader", false, 100, 22, 8);

            rex.Defend();
            int dmg = vader.NormalAttack(rex);
            Console.WriteLine($"Vader hits Rex for {dmg} damage. Rex's health: {rex.Health}");

            dmg = vader.NormalAttack(rex);
            Console.WriteLine($"Vader hits Rex for {dmg} damage. Rex's health: {rex.Health}");

            Console.ReadKey();
        }
    }
}
