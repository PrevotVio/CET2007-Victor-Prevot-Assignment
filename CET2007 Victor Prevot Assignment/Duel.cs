using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace CET2007_Victor_Prevot_Assignment
{
    public class Duel
    {
        private Character PlayerCharacter;
        private Character EnemyCharacter;
        private IObserver[] observers;
        private int observersCount;

        public Duel(Character playerCharacter, Character enemyCharacter)
        {
            PlayerCharacter = playerCharacter;
            EnemyCharacter = enemyCharacter;
            observers = new IObserver[5];
            observersCount = 0;
        }
        public void Register(IObserver observer)
        {
            if (observersCount < observers.Length)
            {
                observers[observersCount] = observer;
                observersCount += 1;
                Logger.GetInstance().Log($"{observer.Name} registered.");
            }
        }

        private void Broadcast(string message)
        {
            for (int i = 0; i < observersCount; i++)
            {
                observers[i].Update(message);
            }
        }

        public void Run()
        {
            bool isRunning = true;
            int roundNumber = 1;

            Broadcast($"Duel started: {PlayerCharacter.Name} vs {EnemyCharacter.Name}");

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
                        string attackMessage;

                        if (PlayerCharacter.LastAttackCriticalHit)
                        {
                            attackMessage = $"CRITICAL HIT! {PlayerCharacter.Name} hits {EnemyCharacter.Name} for {attackDamage} damage!";
                        }
                        else
                        {
                            attackMessage = $"{PlayerCharacter.Name} hits {EnemyCharacter.Name} for {attackDamage} damage!";
                        }

                        Console.WriteLine($"[PLAYER] {attackMessage}\n");
                        Broadcast(attackMessage);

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
                        string defendMessage = $"{PlayerCharacter.Name} defends themselves!";

                        Console.WriteLine($"[PLAYER] {defendMessage}\n");
                        Broadcast(defendMessage);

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
                            string abilityMessage = PlayerCharacter.UseSpecialAbility(EnemyCharacter);
                            Console.WriteLine($"[PLAYER] {abilityMessage}\n");
                            Broadcast(abilityMessage);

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
                        Broadcast($"Player ({PlayerCharacter.Name}) quit the duel.");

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
                    Broadcast($"Duel ended: {PlayerCharacter.Name} defeats {EnemyCharacter.Name}.");
                    Console.Write("Press any key to continue...");
                    Console.ReadKey();
                    isRunning = false;
                }
                else if (PlayerCharacter.IsDefeated())
                {
                    DuelOverScreen();
                    Console.WriteLine($"{EnemyCharacter.Name} wins the duel. The {EnemyCharacter.LightOrDarkSide()} Side prevails! You lose!\n");
                    Broadcast($"Duel ended: {EnemyCharacter.Name} defeats {PlayerCharacter.Name}.");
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
                string burnMessage = $"{EnemyCharacter.Name} burns for {burnDamage} damage!";
                
                Console.WriteLine($"[ENEMY]  {burnMessage}\n");
                Broadcast(burnMessage);

                if (EnemyCharacter.IsDefeated())
                {
                    return;
                }
            }

            bool enemyWasConcussed = EnemyCharacter.IsConcussed;
            int attackDamage = EnemyCharacter.NormalAttack(PlayerCharacter);
            string enemyAttackMessage;

            if (EnemyCharacter.LastAttackMissed)
            {
                enemyAttackMessage = $"{EnemyCharacter.Name} loses their footing and misses!";
            }
            else if (EnemyCharacter.LastAttackCriticalHit)
            {
                enemyAttackMessage = $"CRITICAL HIT! {EnemyCharacter.Name} hits {PlayerCharacter.Name} for {attackDamage} damage!";
            }
            else if (enemyWasConcussed)
            {
                enemyAttackMessage = $"{EnemyCharacter.Name} is dazed and hits {PlayerCharacter.Name} for {attackDamage} damage!";
            }
            else
            {
                enemyAttackMessage = $"{EnemyCharacter.Name} hits {PlayerCharacter.Name} for {attackDamage} damage!";
            }

            Console.WriteLine($"[ENEMY]  {enemyAttackMessage}\n");
            Broadcast(enemyAttackMessage);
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
