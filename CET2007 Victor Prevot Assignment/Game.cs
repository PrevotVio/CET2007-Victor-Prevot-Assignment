using System;
using System.Collections.Generic;

namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// Main game class. Holds the list of all the characters and runs the main menu. Handles the entire game's logic.
    /// </summary>
    public class Game
    {
        /// <summary>
        /// List of all of the characters in the game.
        /// </summary>
        private List<Character> characters;

        /// <summary>
        /// Random object that's used to pick a random enemy for each duel.
        /// </summary>
        private Random random = new Random();

        /// <summary>
        /// Creates the game, and fills the characters list with the six characters by using the CharacterFactory.
        /// </summary>
        public Game()
        {
            characters = new List<Character>();
            characters.Add(CharacterFactory.CreateCharacter("ForceWielder", 1, "Luke Skywalker", true, 110, 22, 9));
            characters.Add(CharacterFactory.CreateCharacter("ForceWielder", 2, "Darth Vader", false, 115, 22, 10));
            characters.Add(CharacterFactory.CreateCharacter("BountyHunter", 3, "The Mandalorian", true, 100, 24, 8));
            characters.Add(CharacterFactory.CreateCharacter("BountyHunter", 4, "Boba Fett", false, 90, 26, 6));
            characters.Add(CharacterFactory.CreateCharacter("Trooper", 5, "Commander Rex", true, 125, 19, 12));
            characters.Add(CharacterFactory.CreateCharacter("Trooper", 6, "B1 Droid", false, 115, 21, 10));
        }

        /// <summary>
        /// Displays the main menu, and handles the user's input choice, repeating until the user chooses to exit the game.
        /// </summary>
        public void Run()
        {
            Character playerCharacter;
            Character enemyCharacter;
            bool menuIsRunning = true;

            while (menuIsRunning)
            {
                Console.Clear();
                Console.WriteLine("=======================");
                Console.WriteLine("====== MAIN MENU ======");
                Console.WriteLine("=======================\n");
                Console.WriteLine("1. Start duel");
                Console.WriteLine("2. Search for characters");
                Console.WriteLine("3. Sort characters");
                Console.WriteLine("4. View characters");
                Console.WriteLine("5. Exit");

                Console.Write("\nChoose an option: ");
                string userChoice = Console.ReadLine();
                Console.WriteLine();

                switch (userChoice)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("===================================");
                        Console.WriteLine("====== CHOOSE YOUR CHARACTER ======");
                        Console.WriteLine("===================================\n");

                        playerCharacter = ChooseCharacter();
                        enemyCharacter = ChooseEnemy(playerCharacter);

                        Console.WriteLine($"\nYou chose {playerCharacter.Name} ({playerCharacter.GetCharacterTypeName()})\n");
                        Console.WriteLine($"Your opponent is {enemyCharacter.Name} ({enemyCharacter.GetCharacterTypeName()})\n");

                        Console.Write("Press any key to start the duel...");
                        Console.ReadKey();

                        Duel duel = new Duel(playerCharacter, enemyCharacter);
                        DuelLogObserver duelLog = new DuelLogObserver("Duel log");
                        duel.Register(duelLog);
                        duel.Run();

                        playerCharacter.ResetCharacterForNextBattle();
                        enemyCharacter.ResetCharacterForNextBattle();

                        break;
                    case "2":
                        Console.Clear();
                        Console.WriteLine("===================================");
                        Console.WriteLine("====== CHARACTER SEARCH MENU ======");
                        Console.WriteLine("===================================\n");

                        SearchForCharacter();

                        Console.Write("Press any key to return to the menu...");
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.WriteLine("Sorting characters...\n");
                        Console.Write("Press any key to return to the menu...");
                        Console.ReadKey();
                        break;
                    case "4":
                        Console.Clear();
                        Console.WriteLine("============================");
                        Console.WriteLine("====== ALL CHARACTERS ======");
                        Console.WriteLine("============================\n");

                        foreach (Character c in characters)
                        {
                            Console.WriteLine(c);
                            Console.WriteLine();
                        }

                        Console.Write("Press any key to return to the menu...");
                        Console.ReadKey();
                        break;
                    case "5":
                        Console.WriteLine("Exiting program.\n");
                        Console.Write("Press any key to exit the program...");
                        Console.ReadKey();

                        menuIsRunning = false;

                        break;
                    default:
                        Console.WriteLine("Invalid choice.\n");
                        Console.Write("Press any key to return to the menu...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        /// <summary>
        /// Lists every character, and prompts the user to pick one by the number (ID) of the character.
        /// Keeps repeating and asking the user until a valid number in the given range is entered.
        /// </summary>
        /// <returns>The character the user picked.</returns>
        private Character ChooseCharacter()
        {
            for (int i = 0; i < characters.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {characters[i].Name} ({characters[i].GetCharacterTypeName()})");
            }

            bool inputIsValid = false;
            int userInput = 0;
            
            while (!inputIsValid)
            {
                Console.Write("\nChoose your character: ");

                try
                {
                    userInput = int.Parse(Console.ReadLine());

                    if (userInput < 1 || userInput > characters.Count)
                    {
                        Console.WriteLine($"\nChosen character must be between 1 and {characters.Count}.");
                    }
                    else
                    {
                        inputIsValid = true;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("\nPlease enter a number.");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Unexpected error. Reason: {e.Message}");
                }
            }

            return characters[userInput - 1];
        }

        /// <summary>
        /// Chooses a random enemy from the added list of characters. 
        /// Always chooses the opposite side of the side of the Force than that the player chooses.
        /// </summary>
        /// <param name="playerCharacter">The character that the player chose.</param>
        /// <returns>A random enemy character from the other side of the Force.</returns>
        private Character ChooseEnemy(Character playerCharacter)
        {
            Character enemyCharacter;

            do
            {
                enemyCharacter = characters[random.Next(0, characters.Count)];
            }
            while (playerCharacter.IsLightSide == enemyCharacter.IsLightSide);

            return enemyCharacter;
        }

        /// <summary>
        /// Searches the characters list for a character with the given ID using the linear search algorithm.
        /// Overloaded method.
        /// </summary>
        /// <param name="id">The character ID to search for.</param>
        /// <returns>The character with that ID, or returns null if the character isn't found.</returns>
        private Character FindCharacter(int id)
        {
            foreach (Character c in characters)
            {
                if (id == c.ID)
                {
                    return c;
                }
            }

            return null;
        }

        /// <summary>
        /// Searches the characters list for a character with the given name using the linear search algorithm.
        /// Overloaded method.
        /// </summary>
        /// <param name="name">The character name to search for.</param>
        /// <returns>The character with that name, or returns null if the character isn't found.</returns>
        private Character FindCharacter(string name)
        {
            foreach (Character c in characters)
            {
                if (name.ToLower() == c.Name.ToLower())
                {
                    return c;
                }
            }

            return null;
        }

        /// <summary>
        /// Displays as search menu. Asks the user whether to search by character name or ID (or go back), then reads the search value,
        /// and shows the character found, or a "character not found" message. Keeps asking until a valid choice is made.
        /// </summary>
        private void SearchForCharacter()
        {
            bool inputIsValid = false;
            string userInput;

            while (!inputIsValid)
            {
                Console.Write("Search character by (Name/ID), or (Back) to return: ");

                userInput = Console.ReadLine().ToLower().Trim();

                if (userInput == "name")
                {
                    Console.Write("\nEnter character name: ");
                    string name = Console.ReadLine().Trim();

                    Character foundCharacter = FindCharacter(name);

                    if (foundCharacter != null)
                    {
                        Console.WriteLine("\n--- Character found! ---");
                        Console.WriteLine($"\n{foundCharacter}\n");
                    }
                    else
                    {
                        Console.WriteLine($"\nNo character found with the name {name}.\n");
                    }

                    inputIsValid = true;
                }
                else if (userInput == "id")
                {
                    try
                    {
                        Console.Write("\nEnter character ID: ");
                        int id = int.Parse(Console.ReadLine());

                        Character foundCharacter = FindCharacter(id);

                        if (foundCharacter != null)
                        {
                            Console.WriteLine("\n--- Character found! ---");
                            Console.WriteLine($"\n{foundCharacter}\n");
                        }
                        else
                        {
                            Console.WriteLine($"\nNo character found with the ID {id}.\n");
                        }

                        inputIsValid = true;
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("\nPlease enter a number.\n");
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"\nUnexpected error. Reason: {e.Message}\n");
                    }
                }
                else if (userInput == "back")
                {
                    Console.WriteLine();
                    inputIsValid = true;
                }
                else
                {
                    Console.WriteLine("\nPlease enter (Name/ID), or (Back) to return.\n");
                }
            }
        }
    }
}