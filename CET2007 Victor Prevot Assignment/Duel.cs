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
            int roundNumber = 1;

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
                        DisplayRoundNumber(roundNumber);
                        int attackDamage = PlayerCharacter.NormalAttack(EnemyCharacter);

                        if (PlayerCharacter.LastAttackCriticalHit)
                        {
                            Console.WriteLine($"[PLAYER] CRITICAL HIT! {PlayerCharacter.Name} hits {EnemyCharacter.Name} for {attackDamage} damage!\n");
                        }
                        else
                        {
                            Console.WriteLine($"[PLAYER] {PlayerCharacter.Name} hits {EnemyCharacter.Name} for {attackDamage} damage!\n");
                        }

                        if (!EnemyCharacter.IsDefeated())
                        {
                            EnemyTurn();
                        }

                        PlayerCharacter.ReduceSpecialAbilityCooldown();
                        roundNumber += 1;

                        Console.Write("Press any key to continue...");
                        Console.ReadKey();
                        break;
                    case "2":
                        DisplayRoundNumber(roundNumber);
                        PlayerCharacter.Defend();
                        Console.WriteLine($"[PLAYER] {PlayerCharacter.Name} defends themselves!\n");

                        EnemyTurn();

                        PlayerCharacter.ReduceSpecialAbilityCooldown();
                        roundNumber += 1;

                        Console.Write("Press any key to continue...");
                        Console.ReadKey();
                        break;
                    case "3":
                        try
                        {
                            DisplayRoundNumber(roundNumber);
                            Console.Write("[PLAYER] ");
                            PlayerCharacter.UseSpecialAbility(EnemyCharacter);

                            if (!EnemyCharacter.IsDefeated())
                            {
                                EnemyTurn();
                            }

                            PlayerCharacter.ReduceSpecialAbilityCooldown();
                            roundNumber += 1;
                        }
                        catch (SpecialAbilityOnCooldownException e)
                        {
                            Console.WriteLine($"{e.Message}\n");
                        }
                        catch (FullHealthException e)
                        {
                            Console.WriteLine($"{e.Message}\n");
                        }
                        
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
            if (EnemyCharacter.BurnDamage > 0)
            {
                int burnDamage = EnemyCharacter.TakeLightningBurnDamage();
                Console.WriteLine($"[ENEMY]  {EnemyCharacter.Name} burns for {burnDamage} damage!\n");

                if (EnemyCharacter.IsDefeated())
                {
                    return;
                }
            }

            bool enemyWasConcussed = EnemyCharacter.IsConcussed;
            int attackDamage = EnemyCharacter.NormalAttack(PlayerCharacter);

            if (EnemyCharacter.LastAttackMissed)
            {
                Console.WriteLine($"[ENEMY]  {EnemyCharacter.Name} loses their footing and misses!\n");
            }
            else if (EnemyCharacter.LastAttackCriticalHit)
            {
                Console.WriteLine($"[ENEMY]  CRITICAL HIT! {EnemyCharacter.Name} hits {PlayerCharacter.Name} for {attackDamage} damage!\n");
            }
            else if (enemyWasConcussed)
            {
                Console.WriteLine($"[ENEMY]  {EnemyCharacter.Name} is dazed and hits {PlayerCharacter.Name} for {attackDamage} damage!\n");
            }
            else
            {
                Console.WriteLine($"[ENEMY]  {EnemyCharacter.Name} hits {PlayerCharacter.Name} for {attackDamage} damage!\n");
            }
        }

        private void DisplayRoundNumber(int roundNumber)
        {
            Console.WriteLine($"--------- ROUND {roundNumber} ---------\n");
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
