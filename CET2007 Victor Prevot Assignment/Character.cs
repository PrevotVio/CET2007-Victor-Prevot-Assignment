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

        public Character(int id, string name, bool isLightSide, int health, int attack, int defence)
        {
            ID = id;
            Name = name;
            IsLightSide = isLightSide;
            Health = health;
            MaxHealth = health;
            Attack = attack;
            Defence = defence;
        }

        public abstract void UseSpecialAbility(Character enemy);

        public void TakeDamage(int amount)
        {
            if (amount < 0)
            { 
                throw new ArgumentException("Damage cannot be negative.");
            }

            Health -= amount;

            if (Health < 0)
            {
                Health = 0;
            }
        }
    }
}
