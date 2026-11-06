using System;

namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// Data for a single duel as it is stored in duels.json.
    /// </summary>
    public class DuelSaveData
    {
        /// <summary>Name of the player character.</summary>
        public string PlayerCharacterName { get; set; }
        /// <summary>Name of the enemy character.</summary>
        public string EnemyCharacterName { get; set; }
        /// <summary>Result of the duel.</summary>
        public string DuelResult { get; set; }
        /// <summary>How many rounds the duel lasted.</summary>
        public int RoundsNumber { get; set; }
        /// <summary>Date and time of when the duel finished.</summary>
        public DateTime Date { get; set; }
    }
}