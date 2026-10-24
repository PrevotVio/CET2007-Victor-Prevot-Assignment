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
        public int SpecialAbilityTurnsCooldown { get; private set; }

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
        }

        public abstract void UseSpecialAbility(Character enemy);

        public abstract string GetCharacterTypeName();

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

        public int NormalAttack(Character enemy)
        {
            int initialDamage = Attack - enemy.Defence;

            if (initialDamage < 1)
            {
                initialDamage = 1;
            }

            int damageTaken = enemy.TakeDamage(initialDamage);

            return damageTaken;
        }

        public void Defend()
        {
            IsDefending = true;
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

        public void ResetCharacterForNextBattle()
        {
            Health = MaxHealth;
            IsDefending = false;
            SpecialAbilityTurnsCooldown = 0;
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

        public override string ToString()
        {
            return $"Character name: {Name}\nSide: {LightOrDarkSide()}\nType: {GetCharacterTypeName()}\nCurrent health: {Health}/{MaxHealth}\nAttack: {Attack}\nDefence: {Defence}";
        }
    }
}
