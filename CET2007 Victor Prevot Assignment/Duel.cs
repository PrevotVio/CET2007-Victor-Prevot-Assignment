using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    public class Duel
    {
        private Character PlayerCharacter;
        private Character EnemyCharacter;

        public Duel(Character playerCharacter, Character enemyCharacter)
        {
            PlayerCharacter = playerCharacter;
            EnemyCharacter = enemyCharacter;
        }

        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("==================");
                Console.WriteLine("====== DUEL ======");
                Console.WriteLine("==================\n");

                Console.WriteLine($"{PlayerCharacter.Name}: {PlayerCharacter.Health}/{PlayerCharacter.MaxHealth} HP\n");
                Console.WriteLine($"{EnemyCharacter.Name}: {EnemyCharacter.Health}/{EnemyCharacter.MaxHealth} HP\n");

                Console.WriteLine("1. Attack");
                Console.WriteLine("2. Defend");
                Console.WriteLine("3. Special ability");
                Console.WriteLine("4. View info");
                Console.WriteLine("5. Quit duel");

                Console.Write("\nChoose an option: ");
                string userChoice = Console.ReadLine();
                Console.WriteLine();

                switch (userChoice)
                {
                    case "1":
                        int attackDamage = PlayerCharacter.NormalAttack(EnemyCharacter);
                        Console.WriteLine($"{PlayerCharacter.Name} hits {EnemyCharacter.Name} for {attackDamage} damage!\n");

                        if (!EnemyCharacter.IsDefeated())
                        {
                            EnemyTurn();
                        }

                        Console.Write("Press any key to continue...");
                        Console.ReadKey();
                        break;
                    case "2":
                        PlayerCharacter.Defend();
                        Console.WriteLine($"{PlayerCharacter.Name} defends themselves!\n");

                        EnemyTurn();

                        Console.Write("Press any key to continue...");
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.WriteLine($"{PlayerCharacter.Name} uses their special ability!\n");
                        Console.Write("Press any key to continue...");
                        Console.ReadKey();
                        break;
                    case "4":
                        Console.WriteLine(PlayerCharacter);
                        Console.WriteLine();
                        Console.WriteLine(EnemyCharacter);
                        Console.WriteLine();

                        Console.Write("Press any key to continue...");
                        Console.ReadKey();
                        break;
                    case "5":
                        Console.WriteLine("Quitting the duel.\n");

                        Console.Write("Press any key to return to the menu...");
                        Console.ReadKey();
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.\n");
                        Console.Write("Press any key to continue...");
                        Console.ReadKey();
                        break;
                }

                if (EnemyCharacter.IsDefeated())
                {
                    DuelOverScreen();
                    Console.WriteLine($"{PlayerCharacter.Name} wins the duel. The {PlayerCharacter.LightOrDarkSide()} Side prevails! You win!\n");

                    Console.Write("Press any key to continue...");
                    Console.ReadKey();
                    isRunning = false;
                }
                else if (PlayerCharacter.IsDefeated())
                {
                    DuelOverScreen();
                    Console.WriteLine($"{EnemyCharacter.Name} wins the duel. The {EnemyCharacter.LightOrDarkSide()} Side prevails! You lose!\n");
                    Console.Write("Press any key to continue...");
                    Console.ReadKey();
                    isRunning = false;
                }
            }
        }

        private void EnemyTurn()
        {
            int attackDamage = EnemyCharacter.NormalAttack(PlayerCharacter);

            Console.WriteLine($"{EnemyCharacter.Name} hits {PlayerCharacter.Name} for {attackDamage} damage!\n");
        }

        private void DuelOverScreen()
        {
            Console.Clear();
            Console.WriteLine("=======================");
            Console.WriteLine("====== DUEL OVER ======");
            Console.WriteLine("=======================\n");
            Console.WriteLine($"{PlayerCharacter.Name}: {PlayerCharacter.Health}/{PlayerCharacter.MaxHealth} HP\n");
            Console.WriteLine($"{EnemyCharacter.Name}: {EnemyCharacter.Health}/{EnemyCharacter.MaxHealth} HP\n");
        }
    }
}
