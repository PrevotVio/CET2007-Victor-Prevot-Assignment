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

        public override string GetCharacterTypeName()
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

        public override int GetSpecialAbilityCooldownTurns()
        {
            return 4;
        }

        public override void PerformSpecialAbility(Character enemy)
        {
            if (IsLightSide)
            {
                if (Health == MaxHealth)
                {
                    throw new FullHealthException($"{Name} is already at full health!");
                }

                int cloneStation = (MaxHealth * 20) / 100;
                int healAmount = Heal(cloneStation);
                Console.WriteLine($"{Name} sets up a healing station and heals {healAmount} HP!\n");
            }
            else
            {
                Console.WriteLine($"{Name} calls in a support droid!\n");
                int damage = CalculateNormalAttackDamage(enemy);
                int damageTaken = enemy.TakeDamage(damage);
                Console.WriteLine($"{Name} fires at {enemy.Name} for {damageTaken} damage!");
                if (!enemy.IsDefeated())
                {
                    damageTaken = enemy.TakeDamage(damage);
                    Console.WriteLine($"Support droid fires at {enemy.Name} for {damageTaken} damage!");
                }
                Console.WriteLine("Support droid self destructs!\n");
            }
        }
    }
}
