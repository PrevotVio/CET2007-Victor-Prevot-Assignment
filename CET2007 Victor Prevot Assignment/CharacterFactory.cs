using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// Factory design pattern. Used to create character objects based on the given type string.
    /// </summary>
    public class CharacterFactory
    {
        /// <summary>
        /// Creates and returns a new character subclass instance (ForceWielder, BountyHunter, or Trooper) with the given stats. Type is not case-sensitive.
        /// </summary>
        /// <param name="type">The type of character to create. Supported values are "forcewielder", "bountyhunter", and "trooper".</param>
        /// <param name="id">ID of the character.</param>
        /// <param name="name">Name of the character.</param>
        /// <param name="isLightSide">Shows whether the character is on the light or the dark side. True = light side, False = dark side.</param>
        /// <param name="health">Health of each character.</param>
        /// <param name="attack">The attack of the character.</param>
        /// <param name="defence">The defence of the character.</param>
        /// <returns>A new character instance matching the requested type.</returns>
        /// <exception cref="ArgumentException">Thrown if type is not recognized.</exception>
        public static Character CreateCharacter(string type, int id, string name, bool isLightSide, int health, int attack, int defence)
        {
            switch (type.ToLower())
            {
                case "forcewielder": 
                    return new ForceWielder(id, name, isLightSide, health, attack, defence);
                case "bountyhunter":
                    return new BountyHunter(id, name, isLightSide, health, attack, defence);
                case "trooper":
                    return new Trooper(id, name, isLightSide, health, attack, defence);
                default:
                    throw new ArgumentException($"Unknown character type: {type}");
            }
        }
    }
}
