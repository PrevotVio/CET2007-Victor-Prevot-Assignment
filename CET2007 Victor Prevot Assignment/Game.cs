using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    public class Game
    {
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
                        Console.WriteLine("Viewing characters...");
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
