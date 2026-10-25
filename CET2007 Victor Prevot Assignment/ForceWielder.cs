using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    public class ForceWielder : Character
    {
        public ForceWielder(int id, string name, bool isLightSide, int health, int attack, int defence) : base(id, name, isLightSide, health, attack, defence)
        {
        }

        public override string GetCharacterTypeName()
        {
            if (IsLightSide == true)
            {
                return "Jedi";
            }
            else
            {
                return "Sith";
            }
        }

        public override int GetSpecialAbilityCooldownTurns()
        {
            return 3;
        }

        public override void PerformSpecialAbility(Character enemy)
        {
            Console.WriteLine($"{Name} uses their force ability!\n");
            Console.WriteLine($"{Name} uses their force ability!\n");
        }
    }
}
