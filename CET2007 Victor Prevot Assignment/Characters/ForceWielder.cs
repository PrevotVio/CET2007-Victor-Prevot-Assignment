namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// Represents Force users (Jedi or Sith) who have special Force abilities based on their alignment to the Force (Light/Dark).
    /// </summary>
    public class ForceWielder : Character
    {
        /// <summary>
        /// Passes everything to the Character constructor.
        /// </summary>
        /// <param name="id">ID for the ForceWielder.</param>
        /// <param name="name">Name of the ForceWielder.</param>
        /// <param name="isLightSide">Shows whether the ForceWielder is aligned with the light or the dark side. True = light side, False = dark side.</param>
        /// <param name="health">Health of ForceWielder.</param>
        /// <param name="attack">Attack of ForceWielder.</param>
        /// <param name="defence">Defence of ForceWielder.</param>
        public ForceWielder(int id, string name, bool isLightSide, int health, int attack, int defence) : base(id, name, isLightSide, health, attack, defence)
        {
        }

        /// <summary>
        /// Returns the character type name based on the side of the Force they're on.
        /// </summary>
        /// <returns>A string representing the character type: "Jedi" if aligned with the light side, "Sith" if aligned with the dark side.</returns>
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

        /// <summary>
        /// Gets the number of turns required for the special ability cooldown.
        /// </summary>
        /// <returns>The number of turns for the special ability cooldown. In ForceWielder, it's 3 for both sides.</returns>
        public override int GetSpecialAbilityCooldownTurns()
        {
            return 3;
        }

        /// <summary>
        /// Gets the description of this Force wielder's special ability for the Character guide.
        /// </summary>
        /// <returns>The Force Push description for the light side, or the Force Lightning description for the dark side.</returns>
        public override string GetCharacterSpecialAbilityDescription()
        {
            if (IsLightSide == true)
            {
                return "Force Push (Light)\nHurls the enemy back with a burst of kinetic energy, dealing 75% damage of a normal attack\nand leaving them off-balance with a 50% miss chance on their next strike.\nCooldown: 3 turns";
            }
            else
            {
                return "Force Lightning (Dark)\nChannels raw dark energy to blast the target for 150% damage of a normal attack.\nLingering electrical burns deal an additional 20% damage of the lightning strike\n(ignoring defence) at the start of their next turn.\nCooldown: 3 turns";
            }
        }

        /// <summary>
        /// Executes a special ability against the specified enemy, applying different effects based on the side of the Force they're on.
        /// Light side uses Force Push (75% damage of the normal attack + 50% miss chance in the enemy's next turn). 
        /// Dark side uses Force Lightning (150% damage of the normal attack + 20% burn on enemy's next turn).
        /// </summary>
        /// <param name="enemy">The enemy character targeted by the special ability.</param>
        /// <returns>A message with how much the damage dealt, and that the enemy is knocked off balance (Force Push) or the enemy is burning (Force Lightning).</returns>
        public override string PerformSpecialAbility(Character enemy)
        {
            if (IsLightSide)
            {
                int initialDamage = (CalculateNormalAttackDamage(enemy) * 75) / 100;
                int damage = enemy.TakeDamage(initialDamage);
                enemy.AddMissChance(50, 0);
                return $"{Name} uses Force Push for {damage} damage! {enemy.Name} is knocked off balance.";
            }
            else
            {
                int initialDamage = (CalculateNormalAttackDamage(enemy) * 150) / 100;
                int damage = enemy.TakeDamage(initialDamage);
                int burn = (damage * 20) / 100;
                enemy.AddLightningBurn(burn);
                return $"{Name} unleashes Force Lightning for {damage} damage! {enemy.Name} is burning.";
            }
        }
    }
}