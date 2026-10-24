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

        public override string GetCharacterSideName()
        {
            return "Bounty Hunter";
        }

        public override void UseSpecialAbility(Character enemy)
        {
            Console.WriteLine($"{Name} uses their bounty hunter ability!");
        }
    }
}
