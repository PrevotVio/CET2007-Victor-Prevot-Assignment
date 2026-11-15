using System;
using System.Collections.Generic;

namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// Runs a turn based duel between the player's character and a CPU controlled enemy.
    /// Each round the player picks any given action, after which the enemy attacks, until one of them is defeated or the player quits.
    /// Also broadcasts every duel event to its registered observers.
    /// </summary>
    public class Duel
    {
        /// <summary>
        /// The character that is controlled by the player.
        /// </summary>
        private Character PlayerCharacter;

        /// <summary>
        /// The CPU controlled character (the enemy).
        /// </summary>
        private Character EnemyCharacter;

        /// <summary>
        /// The observers that receive every duel event.
        /// </summary>
        private List<IObserver> Observers;

        /// <summary>
        /// Creates a new duel between the two characters.
        /// </summary>
        /// <param name="playerCharacter">The character that is controlled by the player.</param>
        /// <param name="enemyCharacter">The CPU controlled character (the enemy).</param>
        public Duel(Character playerCharacter, Character enemyCharacter)
        {
            PlayerCharacter = playerCharacter;
            EnemyCharacter = enemyCharacter;
            Observers = new List<IObserver>();
        }

        /// <summary>
        /// Registers an observer so it receives every event that is broadcast during the duel, and logs that the observer was registered.
        /// </summary>
        /// <param name="observer">The observer to add.</param>
        public void Register(IObserver observer)
        {
            Observers.Add(observer);
            Logger.GetInstance().Log($"{observer.Name} registered.");
        }

        /// <summary>
        /// Sends a duel event to every registered observer by calling the observers' update method.
        /// </summary>
        /// <param name="message">Description of the duel event.</param>
        private void Broadcast(string message)
        {
            foreach (IObserver observer in Observers)
            {
                observer.Update(message);
            }
        }

        /// <summary>
        /// Starts the duel and shows the duel menu during each round.
        /// Every time the player chooses an action, it's performed and followed by the enemy's turn.
        /// The duel then ends when one of the characters is defeated
        /// or if the player quits, and then the result is shown and broadcast.
        /// </summary>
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

                ConsoleColour.SwitchConsoleColour($"{PlayerCharacter.Name}: {PlayerCharacter.Health}/{PlayerCharacter.MaxHealth} HP\n", PlayerCharacter.GetSideColour());
                ConsoleColour.SwitchConsoleColour($"{EnemyCharacter.Name}: {EnemyCharacter.Health}/{EnemyCharacter.MaxHealth} HP\n", EnemyCharacter.GetSideColour());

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
                        ConsoleColor attackColour = PlayerCharacter.GetSideColour();

                        if (PlayerCharacter.LastAttackCriticalHit)
                        {
                            attackMessage = $"CRITICAL HIT! {PlayerCharacter.Name} hits {EnemyCharacter.Name} for {attackDamage} damage!";
                            attackColour = ConsoleColor.Yellow;
                        }
                        else
                        {
                            attackMessage = $"{PlayerCharacter.Name} hits {EnemyCharacter.Name} for {attackDamage} damage!";
                        }

                        ConsoleColour.SwitchConsoleColour($"[PLAYER] {attackMessage}\n", attackColour);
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

                        ConsoleColour.SwitchConsoleColour($"[PLAYER] {defendMessage}\n", PlayerCharacter.GetSideColour());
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
                            string abilityMessage = PlayerCharacter.UseSpecialAbility(EnemyCharacter);
                            DisplayRoundNumber(roundNumber);
                            ConsoleColour.SwitchConsoleColour($"[PLAYER] {abilityMessage}\n", PlayerCharacter.GetSideColour());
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
                            ConsoleColour.SwitchConsoleColour($"{e.Message}\n", ConsoleColor.DarkRed);
                        }
                        catch (FullHealthException e)
                        {
                            ConsoleColour.SwitchConsoleColour($"{e.Message}\n", ConsoleColor.DarkRed);
                        }
                        
                        Console.Write("Press any key to continue...");
                        Console.ReadKey();
                        break;
                    case "4":
                        ConsoleColour.SwitchConsoleColour(PlayerCharacter.ToString(), PlayerCharacter.GetSideColour());
                        Console.WriteLine();
                        ConsoleColour.SwitchConsoleColour(EnemyCharacter.ToString(), EnemyCharacter.GetSideColour());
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
                        ConsoleColour.SwitchConsoleColour("Invalid choice.\n", ConsoleColor.DarkRed);
                        Console.Write("Press any key to continue...");
                        Console.ReadKey();
                        break;
                }

                if (EnemyCharacter.IsDefeated())
                {
                    DuelOverScreen();
                    ConsoleColour.SwitchConsoleColour($"{PlayerCharacter.Name} wins the duel. The {PlayerCharacter.LightOrDarkSide()} Side prevails! You win!\n", ConsoleColor.Green);
                    Broadcast($"Duel ended: {PlayerCharacter.Name} defeats {EnemyCharacter.Name}.");
                    Console.Write("Press any key to continue...");
                    Console.ReadKey();
                    isRunning = false;
                }
                else if (PlayerCharacter.IsDefeated())
                {
                    DuelOverScreen();
                    ConsoleColour.SwitchConsoleColour($"{EnemyCharacter.Name} wins the duel. The {EnemyCharacter.LightOrDarkSide()} Side prevails! You lose!\n", ConsoleColor.Red);
                    Broadcast($"Duel ended: {EnemyCharacter.Name} defeats {PlayerCharacter.Name}.");
                    Console.Write("Press any key to continue...");
                    Console.ReadKey();
                    isRunning = false;
                }
            }
        }

        /// <summary>
        /// Runs the enemy's turn. It applies any lightning burn first (stopping if the enemy is defeated),
        /// then the enemy does a normal attack. Prints and broadcasts what happened.
        /// </summary>
        private void EnemyTurn()
        {
            if (EnemyCharacter.BurnDamage > 0)
            {
                int burnDamage = EnemyCharacter.TakeLightningBurnDamage();
                string burnMessage = $"{EnemyCharacter.Name} burns for {burnDamage} damage!";
                ConsoleColor burnColour = EnemyCharacter.GetSideColour();
                
                ConsoleColour.SwitchConsoleColour($"[ENEMY]  {burnMessage}\n", burnColour);
                Broadcast(burnMessage);

                if (EnemyCharacter.IsDefeated())
                {
                    return;
                }
            }

            bool enemyWasConcussed = EnemyCharacter.IsConcussed;
            int attackDamage = EnemyCharacter.NormalAttack(PlayerCharacter);
            string enemyAttackMessage;
            ConsoleColor attackColour = EnemyCharacter.GetSideColour();

            if (EnemyCharacter.LastAttackMissed)
            {
                enemyAttackMessage = $"{EnemyCharacter.Name} loses their footing and misses!";
            }
            else if (EnemyCharacter.LastAttackCriticalHit)
            {
                enemyAttackMessage = $"CRITICAL HIT! {EnemyCharacter.Name} hits {PlayerCharacter.Name} for {attackDamage} damage!";
                attackColour = ConsoleColor.Yellow;
            }
            else if (enemyWasConcussed)
            {
                enemyAttackMessage = $"{EnemyCharacter.Name} is dazed and hits {PlayerCharacter.Name} for {attackDamage} damage!";
            }
            else
            {
                enemyAttackMessage = $"{EnemyCharacter.Name} hits {PlayerCharacter.Name} for {attackDamage} damage!";
            }
            
            ConsoleColour.SwitchConsoleColour($"[ENEMY]  {enemyAttackMessage}\n", attackColour);
            Broadcast(enemyAttackMessage);
        }

        /// <summary>
        /// Prints the current round number as a header ahead of each round.
        /// Broadcasts the round number to its registered observers.
        /// </summary>
        /// <param name="roundNumber">The number of the round to display.</param>
        private void DisplayRoundNumber(int roundNumber)
        {
            Console.WriteLine($"--------- ROUND {roundNumber} ---------\n");
            Broadcast($"--- Round {roundNumber} ---");
        }

        /// <summary>
        /// Clears the screen and shows the "DUEL OVER" header, and the final health of both of the characters.
        /// </summary>
        private void DuelOverScreen()
        {
            Console.Clear();
            Console.WriteLine("=======================");
            Console.WriteLine("====== DUEL OVER ======");
            Console.WriteLine("=======================\n");
            ConsoleColour.SwitchConsoleColour($"{PlayerCharacter.Name}: {PlayerCharacter.Health}/{PlayerCharacter.MaxHealth} HP\n", PlayerCharacter.GetSideColour());
            ConsoleColour.SwitchConsoleColour($"{EnemyCharacter.Name}: {EnemyCharacter.Health}/{EnemyCharacter.MaxHealth} HP\n", EnemyCharacter.GetSideColour());
        }
    }
}