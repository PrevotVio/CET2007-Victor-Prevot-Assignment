using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// Main game class. Holds the list of all the characters, list of duel history and runs the main menu.
    /// Handles the entire game's logic.
    /// </summary>
    public class Game
    {
        /// <summary>
        /// List of all of the characters in the game.
        /// </summary>
        private List<Character> characters;

        /// <summary>
        /// List of all past duels played and their outcome.
        /// </summary>
        private List<DuelSaveData> duelHistory;

        /// <summary>
        /// Random object that's used to pick a random enemy for each duel.
        /// </summary>
        private Random random = new Random();

        /// <summary>File path to characters save data.</summary>
        private const string CharactersFilePath = "characters.json";

        /// <summary>File path to duels save data.</summary>
        private const string DuelsFilePath = "duels.json";

        /// <summary>
        /// Creates the game and creates the characters list, which is then filled by LoadCharacters.
        /// Also creates the history of past duels.
        /// </summary>
        public Game()
        {
            characters = new List<Character>();
            duelHistory = new List<DuelSaveData>();
        }

        /// <summary>
        /// Displays the main menu, and handles the user's input choice, repeating until the user chooses to exit the game.
        /// </summary>
        public void Run()
        {
            Character playerCharacter;
            Character enemyCharacter;

            if (!LoadCharacters() || !LoadDuelHistory())
            {
                Console.Write("Press any key to exit the program...");
                Console.ReadKey();
                return;
            }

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
                Console.WriteLine("5. Characters guide");
                Console.WriteLine("6. View duel history");
                Console.WriteLine("7. Exit");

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

                        ConsoleColour.SwitchConsoleColour($"\nYou chose {playerCharacter.Name} ({playerCharacter.GetCharacterTypeName()})\n", playerCharacter.GetSideColour());
                        ConsoleColour.SwitchConsoleColour($"Your opponent is {enemyCharacter.Name} ({enemyCharacter.GetCharacterTypeName()})\n", enemyCharacter.GetSideColour());

                        Console.Write("Press any key to start the duel...");
                        Console.ReadKey();

                        Duel duel = new Duel(playerCharacter, enemyCharacter);
                        DuelLogObserver duelLog = new DuelLogObserver("Duel log");
                        duel.Register(duelLog);
                        duel.Run();
                        
                        if (!SaveDuelRecord(duel, playerCharacter, enemyCharacter))
                        {
                            Console.Write("Press any key to return to the menu...");
                            Console.ReadKey();
                        }

                        playerCharacter.ResetCharacterForNextDuel();
                        enemyCharacter.ResetCharacterForNextDuel();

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
                        Console.Clear();
                        Console.WriteLine("====================================");
                        Console.WriteLine("====== CHARACTER SORTING MENU ======");
                        Console.WriteLine("====================================\n");
                        
                        SortCharacters();
                        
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
                            ConsoleColour.SwitchConsoleColour(c.ToString(), c.GetSideColour());
                            Console.WriteLine();
                        }

                        Console.Write("Press any key to return to the menu...");
                        Console.ReadKey();
                        break;
                    case "5":
                        Console.Clear();
                        Console.WriteLine("==============================");
                        Console.WriteLine("====== CHARACTERS GUIDE ======");
                        Console.WriteLine("==============================\n");

                        ShowCharactersGuide();

                        Console.Write("Press any key to return to the menu...");
                        Console.ReadKey();
                        break;
                    case "6":
                        Console.Clear();
                        Console.WriteLine("==========================");
                        Console.WriteLine("====== DUEL HISTORY ======");
                        Console.WriteLine("==========================\n");

                        ShowDuelHistory();
                        
                        Console.Write("Press any key to return to the menu...");
                        Console.ReadKey();
                        break;
                    case "7":
                        Console.WriteLine("Exiting program.\n");
                        Console.Write("Press any key to exit the program...");
                        Console.ReadKey();

                        menuIsRunning = false;

                        break;
                    default:
                        ConsoleColour.SwitchConsoleColour("Invalid choice.\n", ConsoleColor.DarkRed);
                        Console.Write("Press any key to return to the menu...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        /// <summary>
        /// Lists every character, and prompts the user to pick one by the number (ID) of the character.
        /// Keeps repeating and asking the user to input a character ID that exists.
        /// </summary>
        /// <returns>The character the user picked.</returns>
        private Character ChooseCharacter()
        {
            foreach (Character c in characters)
            {
                ConsoleColour.SwitchConsoleColour($"{c.ID}. {c.Name} ({c.GetCharacterTypeName()})",  c.GetSideColour());
            }

            bool inputIsValid = false;
            Character character = null;

            while (!inputIsValid)
            {
                Console.Write("\nChoose your character by ID: ");

                try
                {
                    int userInput = int.Parse(Console.ReadLine());
                    character = FindCharacter(userInput);

                    if (character == null)
                    {
                        ConsoleColour.SwitchConsoleColour($"\nNo character with ID {userInput}.", ConsoleColor.DarkRed);
                    }
                    else
                    {
                        inputIsValid = true;
                    }
                }
                catch (FormatException)
                {
                    ConsoleColour.SwitchConsoleColour("\nPlease enter an ID number.", ConsoleColor.DarkRed);
                }
                catch (Exception e)
                {
                    ConsoleColour.SwitchConsoleColour($"Unexpected error. Reason: {e.Message}", ConsoleColor.DarkRed);
                }
            }

            return character;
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
                        ConsoleColour.SwitchConsoleColour($"\n{foundCharacter}\n", foundCharacter.GetSideColour());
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
                            ConsoleColour.SwitchConsoleColour($"\n{foundCharacter}\n", foundCharacter.GetSideColour());
                        }
                        else
                        {
                            Console.WriteLine($"\nNo character found with the ID {id}.\n");
                        }

                        inputIsValid = true;
                    }
                    catch (FormatException)
                    {
                        ConsoleColour.SwitchConsoleColour("\nPlease enter a number.\n", ConsoleColor.DarkRed);
                    }
                    catch (Exception e)
                    {
                        ConsoleColour.SwitchConsoleColour($"\nUnexpected error. Reason: {e.Message}\n", ConsoleColor.DarkRed);
                    }
                }
                else if (userInput == "back")
                {
                    Console.WriteLine();
                    inputIsValid = true;
                }
                else
                {
                    ConsoleColour.SwitchConsoleColour("\nPlease enter (Name/ID), or (Back) to return.\n", ConsoleColor.DarkRed);
                }
            }
        }

        /// <summary>
        /// Sorts a list of characters by the chosen stat, from highest to lowest, using insertion sort.
        /// Insertion sort is O(n²), chosen since it suits small lists like the character roster.
        /// </summary>
        /// <param name="list">List of characters to sort.</param>
        /// <param name="stat">The stat to sort by: "health", "attack" or "defence".</param>
        private void InsertionSort(List<Character> list, string stat)
        {
            for (int i = 1; i < list.Count; i++)
            {
                Character key = list[i];
                int j = i - 1;
                
                while (j >= 0 && GetSortValue(list[j], stat) < GetSortValue(key, stat))
                {
                    list[j + 1] = list[j];
                    j--;
                }

                list[j + 1] = key;
            } 
        }

        /// <summary>
        /// Displays the sort menu and asks the user which stat to sort the characters by (health, attack or defence), or to go back to the main menu.
        /// Sorts a copy of the characters list so that the original roster is unchanged,
        /// and shows each character's rank, name, ID and stat, from highest to lowest.
        /// Loops until the right choice is entered.
        /// </summary>
        private void SortCharacters()
        {
            bool inputIsValid = false;
            string userInput;
            
            while (!inputIsValid)
            {
                Console.Write("Sort characters by (Health/Attack/Defence), or (Back) to return: ");

                userInput = Console.ReadLine().ToLower().Trim();

                if (userInput == "health" || userInput == "attack" || userInput == "defence")
                {
                    List<Character> sortedCharacters = new List<Character>(characters);
                    
                    InsertionSort(sortedCharacters, userInput);

                    Console.WriteLine($"\nCharacters sorted by {userInput} (highest first):\n");
                    int i = 1;
                    
                    foreach (Character c in sortedCharacters)
                    {
                        int stat = GetSortValue(c, userInput);
                        ConsoleColour.SwitchConsoleColour($"{i}. {c.Name} (ID {c.ID}): {stat}", c.GetSideColour());
                        i++;
                    }

                    Console.WriteLine();
                    inputIsValid = true;
                }
                else if (userInput == "back")
                {
                    Console.WriteLine();
                    inputIsValid = true;
                }
                else
                {
                    ConsoleColour.SwitchConsoleColour("\nPlease enter (Health/Attack/Defence), or (Back) to return.\n", ConsoleColor.DarkRed);
                }
            }
        }

        /// <summary>
        /// Gets the value of the chosen stat from a character, so the sort can compare any stat by only using one method.
        /// </summary>
        /// <param name="character">Character to read the stat from.</param>
        /// <param name="stat">The stat to read: "health", "attack" or "defence".</param>
        /// <returns>Character's max health, attack or defence stat.</returns>
        /// <exception cref="ArgumentException">Thrown when the stat name isn't "health", "attack" or "defence".</exception>
        private int GetSortValue(Character character, string stat)
        {
            switch (stat)
            {
                case "health":
                    return character.MaxHealth;
                case "attack":
                    return character.Attack;
                case "defence":
                    return character.Defence;
                default:
                    throw new ArgumentException($"Unknown stat: {stat}.");
            }
        }

        /// <summary>
        /// Displays the characters guide. Shows the combat basics (attack, defence and critical hits).
        /// Lists every character's description of their special ability.
        /// </summary>
        private void ShowCharactersGuide()
        {
            Console.WriteLine("--- Combat basics ---\n");
            Console.WriteLine("Normal attack: Attacker's attack minus Defender's defence (minimum 1 damage).\n");
            Console.WriteLine("Defend: Halves the next hit from the enemy and lowers special cooldown by an extra turn.\n");
            Console.WriteLine("Every normal attack has a 10% chance to be a critical hit (double damage).");

            Console.WriteLine("\n--- Special abilities guide ---\n");
            foreach (Character c in characters)
            {
                ConsoleColour.SwitchConsoleColour($"{c.ID}. {c.Name} ({c.GetCharacterTypeName()})",  c.GetSideColour());
                Console.WriteLine($"{c.GetCharacterSpecialAbilityDescription()}\n");
            }
        }

        /// <summary>
        /// Displays the duel history, newest duel first. Each line shows the date, both characters, the result and the rounds played.
        /// Wins are shown in green, losses in red, and quits in the normal colour (As per legend).
        /// If no duels have been played yet, a message says so instead.
        /// Shows a reversed copy of the duel history, so the saved order is unchanged.
        /// </summary>
        private void ShowDuelHistory()
        {
            if (duelHistory.Count == 0)
            {
                Console.WriteLine("No duels played yet.\n");
                return;
            }

            ConsoleColour.SwitchConsoleColour("Green - Player won.", ConsoleColor.Green);
            ConsoleColour.SwitchConsoleColour("Red - Enemy won.\n", ConsoleColor.Red);
            Console.WriteLine("Duels sorted by newest to oldest:\n");

            List<DuelSaveData> duelHistoryNewest = new List<DuelSaveData>(duelHistory);
            duelHistoryNewest.Reverse();
            int i = 1;

            foreach (DuelSaveData d in duelHistoryNewest)
            {
                string duelMessage = $"{i}. {d.Date.ToString("yyyy-MM-dd HH:mm")} | {d.PlayerCharacterName} vs {d.EnemyCharacterName} | {d.DuelResult} | {d.RoundsPlayed} rounds";

                if (d.DuelResult == "Player won")
                {
                    ConsoleColour.SwitchConsoleColour(duelMessage, ConsoleColor.Green);
                }
                else if (d.DuelResult == "Enemy won")
                {
                    ConsoleColour.SwitchConsoleColour(duelMessage, ConsoleColor.Red);
                }
                else
                {
                    Console.WriteLine(duelMessage);
                }

                i++;
            }
            
            Console.WriteLine();
        }

        /// <summary>
        /// Loads the characters from characters.json using the SaveDataManager, and turns each saved record
        /// into an actual character with the CharacterFactory, before adding it to the characters list.
        /// Each record is checked for a valid ID, a name and type, valid stats and no duplicate IDs,
        /// and the roster must have at least one light side and one dark side character.
        /// If the file is missing, malformed or contains invalid data, an error message is shown and logged.
        /// </summary>
        /// <returns>True if the characters were loaded successfully, and false if they couldn't be loaded.</returns>
        private bool LoadCharacters()
        {
            Logger logger = Logger.GetInstance();

            int lightCharacterCount = 0;

            int darkCharacterCount = 0;

            try
            {
                SaveDataManager<CharacterSaveData> saveDataCharacter = new SaveDataManager<CharacterSaveData>(CharactersFilePath);

                List<CharacterSaveData> loadedCharacters = saveDataCharacter.DataLoad();

                foreach (CharacterSaveData c in loadedCharacters)
                {
                    if (c.Name == null || c.Name == "")
                    {
                        throw new ArgumentException($"Character with ID {c.ID} is missing a name.");
                    }
                    if (c.ID <= 0)
                    {
                        throw new ArgumentException($"Character {c.Name} has invalid or missing ID.");
                    }
                    if (c.Type == null || c.Type == "")
                    { 
                        throw new ArgumentException($"Character with ID {c.ID} is missing a type.");
                    }
                    if (c.Health <= 0 || c.Attack <= 0 || c.Defence < 0)
                    {
                        throw new ArgumentException($"Character with ID {c.ID} has invalid stats.");
                    }
                    if (FindCharacter(c.ID) != null)
                    {
                        throw new ArgumentException($"Duplicate character ID {c.ID}.");
                    }

                    characters.Add(CharacterFactory.CreateCharacter(c.Type, c.ID, c.Name, c.IsLightSide, c.Health, c.Attack, c.Defence));

                    if (c.IsLightSide)
                    {
                        lightCharacterCount += 1;
                    }
                    else
                    {
                        darkCharacterCount += 1;
                    }
                }

                if (characters.Count == 0)
                {
                    throw new ArgumentException("No characters found.");
                }

                if (lightCharacterCount == 0 || darkCharacterCount == 0)
                {
                    throw new ArgumentException("There must be at least one light side and one dark side character.");
                }

                return true;
            }
            catch (FileNotFoundException)
            {
                ConsoleColour.SwitchConsoleColour($"Error. {CharactersFilePath} was not found.\n", ConsoleColor.DarkRed);
                logger.Log($"[ERROR] {CharactersFilePath} was not found.");
                return false;
            }
            catch (JsonException e)
            {
                ConsoleColour.SwitchConsoleColour($"Error. {CharactersFilePath} is malformed: {e.Message}\n", ConsoleColor.DarkRed);
                logger.Log($"[ERROR] {CharactersFilePath} is malformed: {e.Message}");
                return false;
            }
            catch (ArgumentException e)
            {
                ConsoleColour.SwitchConsoleColour($"Error. {CharactersFilePath} contains invalid data: {e.Message}\n", ConsoleColor.DarkRed);
                logger.Log($"[ERROR] {CharactersFilePath} contains invalid data: {e.Message}");
                return false;
            }
            catch (Exception e)
            {
                ConsoleColour.SwitchConsoleColour($"Unexpected error loading characters from {CharactersFilePath}: {e.Message}\n", ConsoleColor.DarkRed);
                logger.Log($"[ERROR] Unexpected error loading characters from {CharactersFilePath}: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// Loads the duel history from duels.json using the SaveDataManager.
        /// If the file doesn't exist yet, no duels have been played, so the history just stays empty.
        /// If the file is malformed, then an error message is shown and logged, and the program ends.
        /// </summary>
        /// <returns>True if the history was loaded or if the file doesn't exist yet, and false if it couldn't be loaded.</returns>
        private bool LoadDuelHistory()
        {
            Logger logger = Logger.GetInstance();

            try
            {
                SaveDataManager<DuelSaveData> saveDataDuel = new SaveDataManager<DuelSaveData>(DuelsFilePath);

                duelHistory = saveDataDuel.DataLoad();

                return true;
            }
            catch (FileNotFoundException)
            {
                logger.Log($"No duel history found in {DuelsFilePath}, starting with an empty history.");
                return true;
            }
            catch (JsonException e)
            {
                ConsoleColour.SwitchConsoleColour($"Error. {DuelsFilePath} is malformed: {e.Message}\nDelete {DuelsFilePath} to start a new duel history.\n", ConsoleColor.DarkRed);
                logger.Log($"[ERROR] {DuelsFilePath} is malformed: {e.Message}");
                return false;
            }
            catch (Exception e)
            {
                ConsoleColour.SwitchConsoleColour($"Unexpected error loading duel history from {DuelsFilePath}: {e.Message}\n", ConsoleColor.DarkRed);
                logger.Log($"[ERROR] Unexpected error loading duel history from {DuelsFilePath}: {e.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Creates a record of the duel that just finished (shows both characters, the result, rounds played and the date),
        /// then adds it to the duel history, and saves the full history to duels.json using the SaveDataManager.
        /// If the history can't be saved, then an error message is shown and logged, and the game carries on as it was.
        /// </summary>
        /// <param name="duel">The duel that just finished.</param>
        /// <param name="playerCharacter">The player character.</param>
        /// <param name="enemyCharacter">The enemy character.</param>
        /// <returns>True if the duel history was saved, and false if it couldn't be saved.</returns>
        private bool SaveDuelRecord(Duel duel, Character playerCharacter, Character enemyCharacter)
        {
            Logger logger = Logger.GetInstance();

            DuelSaveData duelRecord = new DuelSaveData();
            duelRecord.PlayerCharacterName = playerCharacter.Name;
            duelRecord.EnemyCharacterName = enemyCharacter.Name;
            duelRecord.DuelResult = duel.DuelResult;
            duelRecord.RoundsPlayed = duel.RoundsPlayed;
            duelRecord.Date = DateTime.Now;

            duelHistory.Add(duelRecord);

            try
            {
                SaveDataManager<DuelSaveData> saveDataDuel = new SaveDataManager<DuelSaveData>(DuelsFilePath);
                saveDataDuel.DataSave(duelHistory);
                return true;
            }
            catch (IOException e)
            {
                ConsoleColour.SwitchConsoleColour($"Error. Could not save the duel record to {DuelsFilePath}: {e.Message}\n", ConsoleColor.DarkRed);
                logger.Log($"[ERROR] Could not save the duel record to {DuelsFilePath}: {e.Message}");
                return false;
            }
            catch (Exception e)
            {
                ConsoleColour.SwitchConsoleColour($"Unexpected error saving the duel record to {DuelsFilePath}: {e.Message}\n", ConsoleColor.DarkRed);
                logger.Log($"[ERROR] Unexpected error saving the duel record to {DuelsFilePath}: {e.Message}");
                return false;
            }
        }
    }
}