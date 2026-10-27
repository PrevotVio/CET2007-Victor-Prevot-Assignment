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
            if (IsLightSide)
            {
                int initialDamage = (CalculateNormalAttackDamage(enemy) * 75) / 100;
                int damage = enemy.TakeDamage(initialDamage);
                enemy.AddMissChance(50, 0);
                Console.WriteLine($"{Name} uses Force Push for {damage} damage! {enemy.Name} is knocked off balance.\n");
            }
            else
            {
                int initialDamage = (CalculateNormalAttackDamage(enemy) * 150) / 100;
                int damage = enemy.TakeDamage(initialDamage);
                int burn = (damage * 20) / 100;
                enemy.AddLightningBurn(burn);
                Console.WriteLine($"{Name} unleashes Force Lightning for {damage} damage! {enemy.Name} is burning.\n");
            }
        }
    }
}
