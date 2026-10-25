using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    public class BountyHunter : Character
    {
        public BountyHunter(int id, string name, bool isLightSide, int health, int attack, int defence) : base(id, name, isLightSide, health, attack, defence)
        {
        }

        public override string GetCharacterTypeName()
        {
            return "Bounty Hunter";
        }

        public override int GetSpecialAbilityCooldownTurns()
        {
            if (IsLightSide == true)
            {
                return 2;
            }
            else
            {
                return 3;
            }
        }
        

        public override void PerformSpecialAbility(Character enemy)
        {
            Console.WriteLine($"{Name} uses their bounty hunter ability!\n");
        }
    }
}
