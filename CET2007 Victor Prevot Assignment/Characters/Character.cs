using System;

namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// This is a character base class with health, attack, defence, and special abilities, that every character type inherits from.
    /// </summary>
    public abstract class Character
    {
        /// <summary>Character ID.</summary>
        public int ID { get; private set; }
        /// <summary>Character name.</summary>
        public string Name { get; private set; }
        /// <summary>Side check: true for light side, false for dark side.</summary>
        public bool IsLightSide { get; private set; }
        /// <summary>Current HP value, minimum 0.</summary>
        public int Health { get; private set; }
        /// <summary>Max HP limit when healing.</summary>
        public int MaxHealth { get; private set; }
        /// <summary>Attack power for damage calculation.</summary>
        public int Attack { get; private set; }
        /// <summary>Defence value to reduce taken damage.</summary>
        public int Defence { get; private set; }
        /// <summary>Defend status. If true, take 50% damage next hit then reset.</summary>
        public bool IsDefending { get; private set; }
        /// <summary>Concussed status. Next attack deals 30% less damage.</summary>
        public bool IsConcussed { get; private set; }
        /// <summary>Turns left for special skill cooldown. 0 means can use the special ability.</summary>
        public int SpecialAbilityTurnsCooldown { get; private set; }
        /// <summary>Miss rate for next attack (%).</summary>
        public int MissChance { get; private set; }
        /// <summary>Miss rate to use for next turn after the previous miss/hit.</summary>
        public int NextMissChance { get; private set; }
        /// <summary>Whether the last attack missed or not.</summary>
        public bool LastAttackMissed { get; private set; }
        /// <summary>Whether the last attack was a critical hit.</summary>
        public bool LastAttackCriticalHit { get; private set; }
        /// <summary>Damage from the burn to take at start of turn.</summary>
        public int BurnDamage { get; private set; }
        /// <summary>Random object shared by all characters to calculate miss and crit.</summary>
        private static Random random = new Random();

        /// <summary>
        /// Creates a new character and sets up its starting stats.
        /// </summary>
        /// <param name="id">ID of the character.</param>
        /// <param name="name">Name of the character.</param>
        /// <param name="isLightSide">Shows whether the character is on the light or the dark side. True = light side, False = dark side.</param>
        /// <param name="health">Health of each character that also sets the MaxHealth property.</param>
        /// <param name="attack">Attack of the character. Attack is how hard the character hits.</param>
        /// <param name="defence">Defence of the character. Defence reduces the damage taken by the character.</param>
        public Character(int id, string name, bool isLightSide, int health, int attack, int defence)
        {
            ID = id;
            Name = name;
            IsLightSide = isLightSide;
            Health = health;
            MaxHealth = health;
            Attack = attack;
            Defence = defence;
            IsDefending = false;
            IsConcussed = false;
            SpecialAbilityTurnsCooldown = 0;
            MissChance = 0;
            NextMissChance = 0;
            LastAttackMissed = false;
            LastAttackCriticalHit = false;
            BurnDamage = 0;
        }

        /// <summary>
        /// Abstract method, gets the name of the character type.
        /// </summary>
        /// <returns>Name of the character type. E.g. Jedi, Bounty Hunter, Battle Droid.</returns>
        public abstract string GetCharacterTypeName();

        /// <summary>
        /// Abstract method, it gets the number of turns for the special ability to be available again after use. Each character type sets its own length. 
        /// </summary>
        /// <returns>The number of cooldown turns for the special ability.</returns>
        public abstract int GetSpecialAbilityCooldownTurns();

        /// <summary>
        /// Abstract method, gets a description of the character's special ability, which is then shown in the Character special abilities guide.
        /// Each character subclass returns the description for its own ability, depending on its side of the force.
        /// </summary>
        /// <returns>A description of each character side type's special ability description.</returns>
        public abstract string GetCharacterSpecialAbilityDescription();

        /// <summary>
        /// Executes the character's unique special ability. Defined by each character subclass to affect either themselves or the enemy.
        /// </summary>
        /// <param name="enemy">Enemy character targeted by the ability.</param>
        /// <returns>A message that describes what the special ability did.</returns>
        public abstract string PerformSpecialAbility(Character enemy);

        /// <summary>
        /// Uses the character's special ability in battle. Checks if the skill is off cooldown, applies the effect, and starts the cooldown counter.
        /// </summary>
        /// <param name="enemy">Enemy character targeted by the ability.</param>
        /// <exception cref="SpecialAbilityOnCooldownException">Thrown if the ability is still on cooldown.</exception>
        /// <returns>The message from the special ability, that will be shown and logged by the duel.</returns>
        public string UseSpecialAbility(Character enemy)
        {
            if (!IsSpecialAbilityReady())
            {
                throw new SpecialAbilityOnCooldownException($"Special ability on cooldown for {SpecialAbilityTurnsCooldown} more turn(s).");
            }

            string abilityMessage = PerformSpecialAbility(enemy);

            StartSpecialAbilityCooldown(GetSpecialAbilityCooldownTurns());
            return abilityMessage;
        }

        /// <summary>
        /// Deals damage to the character and updates health. If the character is defending, the hit is halved. Health can't go below 0.
        /// </summary>
        /// <param name="damageAmount">Amount of incoming damage.</param>
        /// <returns>Actual damage taken after accounting for defending.</returns>
        /// <exception cref="ArgumentException">Thrown if damageAmount is less than 0.</exception>
        public int TakeDamage(int damageAmount)
        {
            if (damageAmount < 0)
            { 
                throw new ArgumentException("Damage cannot be negative.");
            }

            if (IsDefending == true)
            {
                damageAmount = damageAmount / 2;
                IsDefending = false;
            }

            Health -= damageAmount;

            if (Health < 0)
            {
                Health = 0;
            }

            return damageAmount;
        }

        /// <summary>
        /// Heals the character and restores health up to MaxHealth. Health can't exceed MaxHealth.
        /// </summary>
        /// <param name="healingAmount">Amount of health to restore.</param>
        /// <returns>Actual amount of health healed. If the character is near full health, they heal less than the amount given.</returns>
        /// <exception cref="ArgumentException">Thrown if healingAmount is less than 0.</exception>
        public int Heal(int healingAmount)
        {
            int oldHealth = Health;

            if (healingAmount < 0)
            {
                throw new ArgumentException("Healing cannot be negative.");
            }

            Health += healingAmount;

            if (Health > MaxHealth)
            {
                Health = MaxHealth;
            }

            return Health - oldHealth;
        }

        /// <summary>
        /// Attacks an enemy with a normal hit. Checks miss chance and critical hit (10% chance for double damage), applies concussed reduction (30% less damage), and deals damage.
        /// Also updates LastAttackMissed, LastAttackCriticalHit, and shifts NextMissChance into MissChance for the duel log.
        /// </summary>
        /// <param name="enemy">Enemy character to attack.</param>
        /// <returns>Actual damage dealt to the enemy. 0 if attack missed.</returns>
        public int NormalAttack(Character enemy)
        {
            LastAttackMissed = false;
            LastAttackCriticalHit = false;

            if (MissChance > 0)
            {
                int chance = random.Next(1, 101);

                if (chance <= MissChance)
                {
                    LastAttackMissed = true;
                }   

                MissChance = NextMissChance;
                NextMissChance = 0;

                if (LastAttackMissed)
                {
                    return 0;
                }
            }

            int criticalAttack = random.Next(1, 101);

            if (criticalAttack <= 10)
            {
                LastAttackCriticalHit = true;
            }

            int initialDamage = CalculateNormalAttackDamage(enemy);

            if (IsConcussed)
            {
                initialDamage = (initialDamage * 70) / 100;
                IsConcussed = false;
            }

            if (LastAttackCriticalHit)
            {
                initialDamage = initialDamage * 2;
            }

            int damageTaken = enemy.TakeDamage(initialDamage);

            return damageTaken;
        }

        /// <summary>
        /// Calculates normal attack damage against an enemy by subtracting their defence from this character's attack. Always does at least 1 damage.
        /// Only works out the number, doesn't apply it. 
        /// </summary>
        /// <param name="enemy">Enemy character being targeted.</param>
        /// <returns>Calculated normal damage before modifiers like critical hit or concussion.</returns>
        public int CalculateNormalAttackDamage(Character enemy)
        {
            int initialDamage = Attack - enemy.Defence;
            
            if (initialDamage < 1)
            {
                initialDamage = 1;
            }

            return initialDamage;
        }

        /// <summary>
        /// Puts the character into defending state (next hit is halved) and lowers the special ability cooldown by 1 turn. 
        /// The cooldown drops an extra turn on top of the normal end-of-turn reduction. This makes defending actually useful. 
        /// </summary>
        public void Defend()
        {
            IsDefending = true;
            ReduceSpecialAbilityCooldown();
        }

        /// <summary>
        /// Sets the character as concussed so their next attack deals 30% less damage.
        /// </summary>
        public void Concuss()
        {
            IsConcussed = true;
        }

        /// <summary>
        /// Checks if the character is defeated based on remaining health.
        /// </summary>
        /// <returns>True if health reached 0, otherwise false.</returns>
        public bool IsDefeated()
        {
            bool defeated;

            if (Health == 0)
            {
                defeated = true;
            }
            else
            {
                defeated = false;
            }

            return defeated;
        }

        /// <summary>
        /// Checks if the character's special ability can be used. It is ready when cooldown reaches 0.
        /// </summary>
        /// <returns>True if the cooldown is 0, otherwise false.</returns>
        public bool IsSpecialAbilityReady()
        {
            bool abilityReady;

            if (SpecialAbilityTurnsCooldown == 0)
            {
                abilityReady = true;
            }
            else
            {
                abilityReady = false;
            }

            return abilityReady;
        }

        /// <summary>
        /// Resets the character for a new duel. Restores health back to MaxHealth and clears all status effects and cooldowns.
        /// </summary>
        public void ResetCharacterForNextDuel()
        {
            Health = MaxHealth;
            IsDefending = false;
            IsConcussed = false;
            SpecialAbilityTurnsCooldown = 0;
            MissChance = 0;
            NextMissChance = 0;
            BurnDamage = 0;
        }

        /// <summary>
        /// Gets the character's faction as a readable string based on IsLightSide.
        /// </summary>
        /// <returns>"Light" if on the light side, otherwise "Dark".</returns>
        public string LightOrDarkSide()
        {
            string characterSide;

            if (IsLightSide == true)
            {
                characterSide = "Light";
            }
            else
            {
                characterSide = "Dark";
            }

            return characterSide;
        }

        /// <summary>
        /// Gets the character's faction colour as an appropriate ConsoleColor.
        /// </summary>
        /// <returns>Cyan console colour if on the light side, otherwise Red.</returns>
        public ConsoleColor GetSideColour()
        {
            if (IsLightSide == true)
            {
                return ConsoleColor.Cyan;
            }
            else
            {
                return ConsoleColor.Red;
            }
        }

        /// <summary>
        /// Reduces special ability cooldown by 1 turn if it is above 0. Cooldown can't go below 0.
        /// </summary>
        public void ReduceSpecialAbilityCooldown()
        {
            if (SpecialAbilityTurnsCooldown > 0)
            {
                SpecialAbilityTurnsCooldown -= 1;
            }
        }

        /// <summary>
        /// Starts the cooldown for the special ability with a set number of turns.
        /// </summary>
        /// <param name="turns">Number of turns before the ability is ready.</param>
        public void StartSpecialAbilityCooldown(int turns)
        {
            SpecialAbilityTurnsCooldown = turns;
        }

        /// <summary>
        /// Sets the miss chance for this turn and the upcoming turn.
        /// </summary>
        /// <param name="missChance">Percentage miss chance for the next attack.</param>
        /// <param name="nextMissChance">Percentage miss chance queued for the turn after.</param>
        public void AddMissChance(int missChance, int nextMissChance)
        {
            MissChance = missChance;
            NextMissChance = nextMissChance;
        }

        /// <summary>
        /// Stores the amount of lightning burn damage this character will take on their turn.
        /// </summary>
        /// <param name="burnDamage">Amount of incoming burn damage.</param>
        public void AddLightningBurn(int burnDamage)
        {
            BurnDamage = burnDamage;
        }

        /// <summary>
        /// Deals pending lightning burn damage to the character, updates health, and resets BurnDamage back to 0.
        /// </summary>
        /// <returns>Actual burn damage taken after accounting for defending.</returns>
        public int TakeLightningBurnDamage()
        {
            int lightningBurnDamage = TakeDamage(BurnDamage);
            BurnDamage = 0;
            return lightningBurnDamage;
        }

        /// <summary>
        /// Formats character stats including name, side, type, health, attack, and defence for display.
        /// </summary>
        /// <returns>Multi-line string showing character summary.</returns>
        public override string ToString()
        {
            return $"ID: {ID}\nCharacter name: {Name}\nSide: {LightOrDarkSide()}\nType: {GetCharacterTypeName()}\nHealth: {Health}/{MaxHealth}\nAttack: {Attack}\nDefence: {Defence}";
        }
    }
}