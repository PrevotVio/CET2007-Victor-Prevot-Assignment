CET2007 - Systems Design and Development Assignment

Made by: Victor Prevot

Description
-----------
This is a turn-based Star Wars duel console game built using C# in Microsoft Visual Studio 2026. 
You pick a character from the Light or Dark side of the Force, and fight against a randomly selected CPU opponent from the opposite side of the Force. 
Also, you can search the character roster, sort characters by their stats, check out the special abilities guide, and view your past duel history.

How to Run
----------
1. Open "CET2007 Victor Prevot Assignment.slnx" in Visual Studio 2026.
2. Build and run the project.

Running Unit Tests
------------------
1. In Visual Studio, go to Test -> Test Explorer.
2. Click "Run All Tests" to run the tests in the UnitTests project.

Main Features & Design
----------------------
- OOP & Inheritance: Abstract Character base class, with ForceWielder, BountyHunter, and Trooper all inheriting from it. 
  Each inheriting class has its own unique Light/Dark side special abilities.
- Faction Flag (IsLightSide): Used so that instead of creating 6 classes for each character, there are only three types that have 2 characters per type.
- Design Patterns:
  -  Factory (CharacterFactory) to create character objects from the JSON data. Chosen so that the type name from characters.json gets turned into the right class in one place.
  -  Singleton (Logger) to write duel events to duel_log.txt. Chosen because it provides a single logging point so any class can log events while only using one instance of logger.
  -  Observer (IObserver & DuelLogObserver) to broadcast duel actions during a match. Chosen so that logging can stay separate from battle logic.
- Algorithms: 
  -  Linear search (by ID or Name)
  -  Insertion Sort (to rank characters by Health, Attack, or Defence). Chosen because the characters roster is small, and ran on a copy of the characters list so the original is unchanged.
- File Handling: Generic SaveDataManager<T> class is used to read characters.json and save/load match history in duels.json. I made it so that the I/O logic works for both data types.
- Custom Exceptions: Handles invalid custom actions using SpecialAbilityOnCooldownException and FullHealthException.