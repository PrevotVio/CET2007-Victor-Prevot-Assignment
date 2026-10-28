using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// Represents Bounty Hunters who have special abilities based on their alignment to the Force (Light/Dark).
    /// </summary>
    public class BountyHunter : Character
    {
        /// <summary>
        /// Passes everything to the Character constructor.
        /// </summary>
        /// <param name="id">ID for the BountyHunter.</param>
        /// <param name="name">Name of the BountyHunter.</param>
        /// <param name="isLightSide">Shows whether the BountyHunter is aligned with the light or the dark side. True = light side, False = dark side.</param>
        /// <param name="health">Health of BountyHunter.</param>
        /// <param name="attack">Attack of BountyHunter.</param>
        /// <param name="defence">Defence of BountyHunter.</param>
        public BountyHunter(int id, string name, bool isLightSide, int health, int attack, int defence) : base(id, name, isLightSide, health, attack, defence)
        {
        }

        /// <summary>
        /// Returns the character type name. Always Bounty Hunter.
        /// </summary>
        /// <returns>A string representing the character type: Bounty Hunter.</returns>
        public override string GetCharacterTypeName()
        {
            return "Bounty Hunter";
        }

        /// <summary>
        /// Gets the number of turns required for the special ability cooldown.
        /// </summary>
        /// <returns>The number of turns for the special ability cooldown. In BountyHunter, it's 2 for the light side, and 3 for the dark side.</returns>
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

        /// <summary>
        /// Executes a special ability against the specified enemy, applying different effects based on the side of the Force they're on.
        /// Light side throws a Smoke Grenade (gives the enemy an 80% miss chance during the enemy's next attack, and 40% on the attack after).
        /// Dark side throws a Concussion Grenade (deals normal attack damage and inflicts concussed on the enemy, where being concussed means the enemy does 30% less damage on their next attack). 
        /// </summary>
        /// <param name="enemy">The enemy character targeted by the special ability.</param>
        /// <returns>It returns a message saying the enemy can barely see (Smoke Grenade), or the damage dealt and that the enemy is dazed (Concussion Grenade).</returns>
        public override string PerformSpecialAbility(Character enemy)
        {
            if (IsLightSide)
            {
                enemy.AddMissChance(80, 40);
                return $"{Name} throws a smoke grenade! {enemy.Name} can barely see.";
            }
            else
            {
                int initialDamage = CalculateNormalAttackDamage(enemy);
                int damage = enemy.TakeDamage(initialDamage);
                enemy.Concuss();
                return $"{Name} throws a concussion grenade for {damage} damage! {enemy.Name} is dazed.";
            }
        }
    }
}
