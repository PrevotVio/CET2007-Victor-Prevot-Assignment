using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    public class Trooper : Character
    {
        public Trooper(int id, string name, bool isLightSide, int health, int attack, int defence) : base(id, name, isLightSide, health, attack, defence)
        { 
        }

        public override string GetCharacterSideName()
        {
            if (IsLightSide == true)
            {
                return "Clone Trooper";
            }
            else 
            {
                return "Battle Droid";
            }
        }

        public override void UseSpecialAbility(Character enemy)
        {
            Console.WriteLine($"{Name} uses their trooper ability!");
        }
    }
}
