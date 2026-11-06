using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// Generic class, that saves and loads a list of any type to and from a JSON file.
    /// Keeps all the file handling in one place, and is used for both CharacterSaveData and DuelSaveData.
    /// </summary>
    /// <typeparam name="T">The type of data saved in the file (CharacterSaveData or DuelSaveData)</typeparam>
    public class SaveDataManager<T>
    {
        /// <summary>Path of the JSON file that this manager writes to and is reading from.</summary>
        private string filePath;
        /// <summary>Singleton pattern logger that is used to record data saves, loads and errors.</summary>
        private Logger logger = Logger.GetInstance();

        /// <summary>
        /// Creates a save data manager for the JSON file that's passed to it.
        /// </summary>
        /// <param name="filePath">Path of the JSON file.</param>
        public SaveDataManager(string filePath)
        {
            this.filePath = filePath;
        }

        /// <summary>
        /// Saves the list to the JSON file, and overwrites what was there before. Errors are logged instead of exiting the program.
        /// </summary>
        /// <param name="items">The data to save.</param>
        public void DataSave(List<T> items)
        {
            try
            {
                JsonSerializerOptions options = new JsonSerializerOptions();
                options.WriteIndented = true;

                string json = JsonSerializer.Serialize(items, options);
                File.WriteAllText(filePath, json);
                logger.Log($"Saved {items.Count} records to {filePath}.");
            }
            catch (IOException e)
            {
                logger.Log($"[ERROR] Could not save to {filePath}: {e.Message}");
            }
            catch (Exception e)
            {
                logger.Log($"[ERROR] Error saving data: {e.Message}");
            }
        }

        /// <summary>
        /// Loads the list from the JSON file. Errors are not caught here, so that we can deal with errors gracefully.
        /// In the game class, upon being called, ends the game with an error message if the file can't be loaded.
        /// </summary>
        /// <returns>The list of data read from the file.</returns>
        /// <exception cref="JsonException">Thrown if the file is malformed, empty or contains no data.</exception>
        public List<T> DataLoad()
        {
            string jsonData = File.ReadAllText(filePath);
            List<T> loadedData = JsonSerializer.Deserialize<List<T>>(jsonData);

            if (loadedData == null)
            {
                throw new JsonException("File is empty, or contains no data.");
            }
            else
            {
                logger.Log($"Loaded {loadedData.Count} records from {filePath}.");
            }

            return loadedData;
        }
    }
}