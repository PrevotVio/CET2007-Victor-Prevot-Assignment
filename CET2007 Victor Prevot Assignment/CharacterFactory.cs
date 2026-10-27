using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    public class CharacterFactory
    {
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
