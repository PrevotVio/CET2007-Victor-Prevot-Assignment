using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    public class Game
    {
        private Character[] characters;

        public Game()
        {
            characters = new Character[6];
            characters[0] = new ForceWielder(1, "Luke Skywalker", true, 100, 22, 8);
            characters[1] = new ForceWielder(2, "Darth Vader", false, 100, 22, 8);
            characters[2] = new BountyHunter(3, "The Mandalorian", true, 90, 25, 6);
            characters[3] = new BountyHunter(4, "Boba Fett", false, 90, 25, 6);
            characters[4] = new Trooper(5, "Commander Rex", true, 120, 18, 12);
            characters[5] = new Trooper(6, "B1 Battle Droid", false, 120, 18, 12);
        }

        public void Run()
        {
            bool menuIsRunning = true;

            while (menuIsRunning)
            {
                Console.WriteLine("1. Start battle");
                Console.WriteLine("2. Search characters");
                Console.WriteLine("3. Sort characters");
                Console.WriteLine("4. View characters");
                Console.WriteLine("5. Exit");
                
                Console.Write("Choose an option: ");
                string userChoice = Console.ReadLine();

                switch (userChoice)
                {
                    case "1":
                        Console.WriteLine("Starting battle...");
                        break;
                    case "2":
                        Console.WriteLine("Searching characters...");
                        break;
                    case "3":
                        Console.WriteLine("Sorting characters...");
                        break;
                    case "4":
                        foreach (Character c in characters)
                        {
                            Console.WriteLine(c);
                            Console.WriteLine();
                        }
                        break;
                    case "5":
                        Console.WriteLine("Exiting program.");
                        menuIsRunning = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}
