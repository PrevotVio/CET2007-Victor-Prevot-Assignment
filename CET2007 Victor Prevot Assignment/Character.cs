using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    public abstract class Character
    {
        public int ID { get; private set; }
        public string Name { get; private set; }
        public bool IsLightSide { get; private set; }
        public int Health { get; private set; }
        public int MaxHealth { get; private set; }
        public int Attack { get; private set; }
        public int Defence { get; private set; }
        public bool IsDefending { get; private set; }
        public bool IsConcussed { get; private set; }
        public int SpecialAbilityTurnsCooldown { get; private set; }
        public int MissChance { get; private set; }
        public int NextMissChance { get; private set; }
        public bool LastAttackMissed { get; private set; }
        public int BurnDamage { get; private set; }
        private static Random random = new Random();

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
            BurnDamage = 0;
        }

        public abstract string GetCharacterTypeName();

        public abstract int GetSpecialAbilityCooldownTurns();

        public abstract void PerformSpecialAbility(Character enemy);

        public void UseSpecialAbility(Character enemy)
        {
            if (!IsSpecialAbilityReady())
            {
                throw new SpecialAbilityOnCooldownException($"Special ability on cooldown for {SpecialAbilityTurnsCooldown} more turn(s).");
            }

            PerformSpecialAbility(enemy);

            StartSpecialAbilityCooldown(GetSpecialAbilityCooldownTurns());
        }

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

        public int NormalAttack(Character enemy)
        {
            LastAttackMissed = false;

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

            int initialDamage = CalculateNormalAttackDamage(enemy);

            if (IsConcussed)
            {
                initialDamage = (initialDamage * 70) / 100;
                IsConcussed = false;
            }

            int damageTaken = enemy.TakeDamage(initialDamage);

            return damageTaken;
        }

        public int CalculateNormalAttackDamage(Character enemy)
        {
            int initialDamage = Attack - enemy.Defence;
            
            if (initialDamage < 1)
            {
                initialDamage = 1;
            }

            return initialDamage;
        }

        public void Defend()
        {
            IsDefending = true;
        }

        public void Concuss()
        {
            IsConcussed = true;
        }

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

        public void ResetCharacterForNextBattle()
        {
            Health = MaxHealth;
            IsDefending = false;
            IsConcussed = false;
            SpecialAbilityTurnsCooldown = 0;
            MissChance = 0;
            NextMissChance = 0;
            BurnDamage = 0;
        }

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

        public void ReduceSpecialAbilityCooldown()
        {
            if (SpecialAbilityTurnsCooldown > 0)
            {
                SpecialAbilityTurnsCooldown -= 1;
            }
        }

        public void StartSpecialAbilityCooldown(int turns)
        {
            SpecialAbilityTurnsCooldown = turns;
        }

        public void AddMissChance(int missChance, int nextMissChance)
        {
            MissChance = missChance;
            NextMissChance = nextMissChance;
        }

        public void AddLightningBurn(int burnDamage)
        {
            BurnDamage = burnDamage;
        }

        public int TakeLightningBurnDamage()
        {
            int lightningBurnDamage = TakeDamage(BurnDamage);
            BurnDamage = 0;
            return lightningBurnDamage;
        }   

        public override string ToString()
        {
            return $"Character name: {Name}\nSide: {LightOrDarkSide()}\nType: {GetCharacterTypeName()}\nCurrent health: {Health}/{MaxHealth}\nAttack: {Attack}\nDefence: {Defence}";
        }
    }
}
