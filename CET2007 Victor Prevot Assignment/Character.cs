using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    public abstract class Character
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public bool IsLightSide { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public int Attack { get; set; }
        public int Defence { get; set; }
        public bool IsDefending { get; set; }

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

        public void ResetCharacterForNextBattle()
        {
            Health = MaxHealth;
            IsDefending = false;
        }

        public override string ToString()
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

            return $"Character name: {Name}\nSide: {characterSide}\nType: {GetCharacterTypeName()}\nCurrent health: {Health}/{MaxHealth}\nAttack: {Attack}\nDefence: {Defence}";
        }
    }
}
