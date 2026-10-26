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
            if (IsLightSide)
            {
                enemy.AddMissChance(80, 40);
                Console.WriteLine($"{Name} throws a smoke grenade! {enemy.Name} can barely see.\n");
            }
            else
            {
                int initialDamage = CalculateNormalAttackDamage(enemy);
                int damage = enemy.TakeDamage(initialDamage);
                enemy.Concuss();
                Console.WriteLine($"{Name} throws a concussion grenade for {damage} damage! {enemy.Name} is dazed.\n");
            }
        }
    }
}
