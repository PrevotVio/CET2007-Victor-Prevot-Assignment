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
            Character[] characters = new Character[6];
            characters[0] = new ForceWielder(1, "Luke Skywalker", true, 100, 22, 8);
            characters[1] = new ForceWielder(2, "Darth Vader", false, 100, 22, 8);
            characters[2] = new BountyHunter(3, "The Mandalorian", true, 90, 25, 6);
            characters[3] = new BountyHunter(4, "Boba Fett", false, 90, 25, 6);
            characters[4] = new Trooper(5, "Commander Rex", true, 120, 18, 12);
            characters[5] = new Trooper(6, "B1 Battle Droid", false, 120, 18, 12);

            for (int i = 0; i < characters.Length; i++)
            {
                Console.WriteLine(characters[i]);
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}
