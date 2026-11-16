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
        private Character playerCharacter;

        /// <summary>
        /// The CPU controlled character (the enemy).
        /// </summary>
        private Character enemyCharacter;

        /// <summary>
        /// The observers that receive every duel event.
        /// </summary>
        private List<IObserver> observers;
        
        /// <summary>
        /// Result of the duel to save into the duels.json record.
        /// </summary>
        public string DuelResult { get; private set; }
        
        /// <summary>
        /// Total rounds played to save into the duels.json record.
        /// </summary>
        public int RoundsPlayed { get; private set; }

        /// <summary>
        /// Creates a new duel between the two characters.
        /// </summary>
        /// <param name="playerCharacter">The character that is controlled by the player.</param>
        /// <param name="enemyCharacter">The CPU controlled character (the enemy).</param>
        public Duel(Character playerCharacter, Character enemyCharacter)
        {
            this.playerCharacter = playerCharacter;
            this.enemyCharacter = enemyCharacter;
            observers = new List<IObserver>();
        }

        /// <summary>
        /// Registers an observer so it receives every event that is broadcast during the duel, and logs that the observer was registered.
        /// </summary>
        /// <param name="observer">The observer to add.</param>
        public void Register(IObserver observer)
        {
            observers.Add(observer);
            Logger.GetInstance().Log($"{observer.Name} registered.");
        }

        /// <summary>
        /// Sends a duel event to every registered observer by calling the observers' update method.
        /// </summary>
        /// <param name="message">Description of the duel event.</param>
        private void Broadcast(string message)
        {
            foreach (IObserver observer in observers)
            {
                observer.Update(message);
            }
        }

        /// <summary>
        /// Starts the duel and shows the duel menu during each round.
        /// Every time the player chooses an action, it's performed and followed by the enemy's turn.
        /// The duel then ends when one of the characters is defeated or if the player quits,
        /// and then the result is shown, broadcast, and stored in DuelResult and RoundsPlayed.
        /// </summary>
        public void Run()
        {
            bool duelIsRunning = true;
            int roundNumber = 1;

            Broadcast($"Duel started: {playerCharacter.Name} vs {enemyCharacter.Name}");

            while (duelIsRunning)
            {
                Console.Clear();
                Console.WriteLine("==================");
                Console.WriteLine("====== DUEL ======");
                Console.WriteLine("==================\n");

                ConsoleColour.SwitchConsoleColour($"{playerCharacter.Name}: {playerCharacter.Health}/{playerCharacter.MaxHealth} HP\n", playerCharacter.GetSideColour());
                ConsoleColour.SwitchConsoleColour($"{enemyCharacter.Name}: {enemyCharacter.Health}/{enemyCharacter.MaxHealth} HP\n", enemyCharacter.GetSideColour());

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
                        int attackDamage = playerCharacter.NormalAttack(enemyCharacter);
                        string attackMessage;
                        ConsoleColor attackColour = playerCharacter.GetSideColour();

                        if (playerCharacter.LastAttackCriticalHit)
                        {
                            attackMessage = $"CRITICAL HIT! {playerCharacter.Name} hits {enemyCharacter.Name} for {attackDamage} damage!";
                            attackColour = ConsoleColor.Yellow;
                        }
                        else
                        {
                            attackMessage = $"{playerCharacter.Name} hits {enemyCharacter.Name} for {attackDamage} damage!";
                        }

                        ConsoleColour.SwitchConsoleColour($"[PLAYER] {attackMessage}\n", attackColour);
                        Broadcast(attackMessage);

                        if (!enemyCharacter.IsDefeated())
                        {
                            EnemyTurn();
                        }

                        playerCharacter.ReduceSpecialAbilityCooldown();
                        roundNumber += 1;

                        Console.Write("Press any key to continue...");
                        Console.ReadKey();
                        break;
                    case "2":
                        DisplayRoundNumber(roundNumber);
                        playerCharacter.Defend();
                        string defendMessage = $"{playerCharacter.Name} defends themselves!";

                        ConsoleColour.SwitchConsoleColour($"[PLAYER] {defendMessage}\n", playerCharacter.GetSideColour());
                        Broadcast(defendMessage);

                        EnemyTurn();

                        playerCharacter.ReduceSpecialAbilityCooldown();
                        roundNumber += 1;

                        Console.Write("Press any key to continue...");
                        Console.ReadKey();
                        break;
                    case "3":
                        try
                        {
                            string abilityMessage = playerCharacter.UseSpecialAbility(enemyCharacter);
                            DisplayRoundNumber(roundNumber);
                            ConsoleColour.SwitchConsoleColour($"[PLAYER] {abilityMessage}\n", playerCharacter.GetSideColour());
                            Broadcast(abilityMessage);

                            if (!enemyCharacter.IsDefeated())
                            {
                                EnemyTurn();
                            }

                            playerCharacter.ReduceSpecialAbilityCooldown();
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
                        ConsoleColour.SwitchConsoleColour(playerCharacter.ToString(), playerCharacter.GetSideColour());
                        Console.WriteLine();
                        ConsoleColour.SwitchConsoleColour(enemyCharacter.ToString(), enemyCharacter.GetSideColour());
                        Console.WriteLine();

                        Console.Write("Press any key to continue...");
                        Console.ReadKey();
                        break;
                    case "5":
                        Console.WriteLine("Quitting the duel.\n");
                        Broadcast($"Player ({playerCharacter.Name}) quit the duel.");

                        Console.Write("Press any key to return to the menu...");
                        Console.ReadKey();
                        DuelResult = "Player quit";
                        RoundsPlayed = roundNumber - 1;
                        duelIsRunning = false;
                        break;
                    default:
                        ConsoleColour.SwitchConsoleColour("Invalid choice.\n", ConsoleColor.DarkRed);
                        Console.Write("Press any key to continue...");
                        Console.ReadKey();
                        break;
                }

                if (enemyCharacter.IsDefeated())
                {
                    DuelOverScreen();
                    ConsoleColour.SwitchConsoleColour($"{playerCharacter.Name} wins the duel. The {playerCharacter.LightOrDarkSide()} Side prevails! You win!\n", ConsoleColor.Green);
                    Broadcast($"Duel ended: {playerCharacter.Name} defeats {enemyCharacter.Name}.");
                    Console.Write("Press any key to continue...");
                    Console.ReadKey();
                    DuelResult = "Player won";
                    RoundsPlayed = roundNumber - 1;
                    duelIsRunning = false;
                }
                else if (playerCharacter.IsDefeated())
                {
                    DuelOverScreen();
                    ConsoleColour.SwitchConsoleColour($"{enemyCharacter.Name} wins the duel. The {enemyCharacter.LightOrDarkSide()} Side prevails! You lose!\n", ConsoleColor.Red);
                    Broadcast($"Duel ended: {enemyCharacter.Name} defeats {playerCharacter.Name}.");
                    Console.Write("Press any key to continue...");
                    Console.ReadKey();
                    DuelResult = "Enemy won";
                    RoundsPlayed = roundNumber - 1;
                    duelIsRunning = false;
                }
            }
        }

        /// <summary>
        /// Runs the enemy's turn. It applies any lightning burn first (stopping if the enemy is defeated),
        /// then the enemy does a normal attack. Prints and broadcasts what happened.
        /// </summary>
        private void EnemyTurn()
        {
            if (enemyCharacter.BurnDamage > 0)
            {
                int burnDamage = enemyCharacter.TakeLightningBurnDamage();
                string burnMessage = $"{enemyCharacter.Name} burns for {burnDamage} damage!";
                ConsoleColor burnColour = enemyCharacter.GetSideColour();
                
                ConsoleColour.SwitchConsoleColour($"[ENEMY]  {burnMessage}\n", burnColour);
                Broadcast(burnMessage);

                if (enemyCharacter.IsDefeated())
                {
                    return;
                }
            }

            bool enemyWasConcussed = enemyCharacter.IsConcussed;
            int attackDamage = enemyCharacter.NormalAttack(playerCharacter);
            string enemyAttackMessage;
            ConsoleColor attackColour = enemyCharacter.GetSideColour();

            if (enemyCharacter.LastAttackMissed)
            {
                enemyAttackMessage = $"{enemyCharacter.Name} loses their footing and misses!";
            }
            else if (enemyCharacter.LastAttackCriticalHit)
            {
                enemyAttackMessage = $"CRITICAL HIT! {enemyCharacter.Name} hits {playerCharacter.Name} for {attackDamage} damage!";
                attackColour = ConsoleColor.Yellow;
            }
            else if (enemyWasConcussed)
            {
                enemyAttackMessage = $"{enemyCharacter.Name} is dazed and hits {playerCharacter.Name} for {attackDamage} damage!";
            }
            else
            {
                enemyAttackMessage = $"{enemyCharacter.Name} hits {playerCharacter.Name} for {attackDamage} damage!";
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
            ConsoleColour.SwitchConsoleColour($"{playerCharacter.Name}: {playerCharacter.Health}/{playerCharacter.MaxHealth} HP\n", playerCharacter.GetSideColour());
            ConsoleColour.SwitchConsoleColour($"{enemyCharacter.Name}: {enemyCharacter.Health}/{enemyCharacter.MaxHealth} HP\n", enemyCharacter.GetSideColour());
        }
    }
}