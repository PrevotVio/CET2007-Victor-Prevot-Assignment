namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// Represents Troopers (Clones or Droids) who have special abilities based on their alignment to the Force (Light/Dark).
    /// </summary>
    public class Trooper : Character
    {
        /// <summary>
        /// Passes everything to the Character constructor.
        /// </summary>
        /// <param name="id">ID of the Trooper.</param>
        /// <param name="name">Name of the Trooper.</param>
        /// <param name="isLightSide">Shows whether the Trooper is aligned with the light or the dark side. True = light side, False = dark side.</param>
        /// <param name="health">Health of Trooper.</param>
        /// <param name="attack">Attack of Trooper.</param>
        /// <param name="defence">Defence of Trooper.</param>
        public Trooper(int id, string name, bool isLightSide, int health, int attack, int defence) : base(id, name, isLightSide, health, attack, defence)
        { 
        }

        /// <summary>
        /// Returns the character type name based on the side of the Force they're on.
        /// </summary>
        /// <returns>A string representing the character type: "Clone Trooper" if aligned with the light side, "Battle Droid" if aligned with the dark side.</returns>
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

        /// <summary>
        /// Gets the number of turns required for the special ability cooldown.
        /// </summary>
        /// <returns>The number of turns for the special ability cooldown. In Trooper, it's 4 for both sides.</returns>
        public override int GetSpecialAbilityCooldownTurns()
        {
            return 4;
        }

        /// <summary>
        /// Gets the description of this trooper's special ability for the Character guide.
        /// </summary>
        /// <returns>The Healing Station description for the light side, or the Support Droid description for the dark side.</returns>
        public override string GetCharacterSpecialAbilityDescription()
        {
            if (IsLightSide == true)
            {
                return "Healing Station (Light)\nSets up a field medical unit that restores 20% of maximum health (capped at full HP).\nCan't be used at full health.\nCooldown: 4 turns";
            }
            else
            {
                return "Support Droid (Dark)\nCalls in an allied support droid to join the attack.\nYou and the droid each fire a normal attack, then the droid self-destructs.\nThe droid only fires if the enemy is still standing after your shot.\nCooldown: 4 turns";
            }
        }

        /// <summary>
        /// Executes a special ability against the specified enemy, applying different effects based on the side of the Force they're on.
        /// Light side uses Healing Station (Heals for 20% of max health). 
        /// Dark side uses Support Droid (Normal attack + calls in a support droid that deals the same amount of damage as the normal attack for the battle droid. Self destructs after that attack.)
        /// </summary>
        /// <param name="enemy">The enemy character targeted by the special ability.</param>
        /// <exception cref="FullHealthException">Thrown when attempting to heal while already at full health (Light side only).</exception>
        /// <returns>A message with the health healed (Healing Station), or the damage from both shots and the droid self destructing (Support Droid).</returns>
        public override string PerformSpecialAbility(Character enemy)
        {
            if (IsLightSide)
            {
                if (Health == MaxHealth)
                {
                    throw new FullHealthException($"{Name} is already at full health!");
                }

                int cloneStation = (MaxHealth * 20) / 100;
                int healAmount = Heal(cloneStation);
                return $"{Name} sets up a healing station and heals {healAmount} HP!";
            }
            else
            {
                string supportDroidMessage = $"{Name} calls in a support droid!\n\n";
                int damage = CalculateNormalAttackDamage(enemy);
                int damageTaken = enemy.TakeDamage(damage);
                supportDroidMessage += $"{Name} fires at {enemy.Name} for {damageTaken} damage!";
                if (!enemy.IsDefeated())
                {
                    damageTaken = enemy.TakeDamage(damage);
                    supportDroidMessage += $"\nSupport droid fires at {enemy.Name} for {damageTaken} damage!";
                }
                supportDroidMessage += "\nSupport droid self destructs!";
                return supportDroidMessage;
            }
        }
    }
}