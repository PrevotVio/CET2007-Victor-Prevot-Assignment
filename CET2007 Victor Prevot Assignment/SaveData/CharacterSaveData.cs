namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// Data for a single character as they are stored in characters.json.
    /// When loading, each one is turned into a real character by the CharacterFactory.
    /// </summary>
    public class CharacterSaveData
    {
        /// <summary>Character class name ("ForceWielder", "BountyHunter" or "Trooper")</summary>
        public string Type { get; set; }
        /// <summary>Character ID.</summary>
        public int ID { get; set; }
        /// <summary>Character name.</summary>
        public string Name { get; set; }
        /// <summary>Side check: true for light side, false for dark side.</summary>
        public bool IsLightSide { get; set; }
        /// <summary>Maximum HP value of the character.</summary>
        public int Health { get; set; }
        /// <summary>Attack power of the character.</summary>
        public int Attack { get; set; }
        /// <summary>Defence value of the character</summary>
        public int Defence { get; set; }
    }
}