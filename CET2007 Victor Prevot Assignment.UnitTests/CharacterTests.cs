using Microsoft.VisualStudio.TestTools.UnitTesting;
using CET2007_Victor_Prevot_Assignment;
using System;

namespace CET2007_Victor_Prevot_Assignment.UnitTests
{
    /// <summary>
    /// Unit tests for the Character class.
    /// </summary>
    [TestClass]
    public class CharacterTests
    {
        /// <summary>
        /// Checks that the miss chance actually switches to next miss chance.
        /// </summary>
        [TestMethod]
        public void MissChance_ChangesToNextMiss()
        {
            Character forceWielder = new ForceWielder(1, "Test ForceWielder", true, 100, 25, 5);
            Character droid = new Trooper(2, "Test Droid", false, 100, 25, 5);
            forceWielder.AddMissChance(100, 50);

            forceWielder.NormalAttack(droid);

            Assert.AreEqual(50, forceWielder.MissChance);
        }

        /// <summary>
        /// Checks that if a normal attack deals more damage than health left, health stops at zero.
        /// </summary>
        [TestMethod]
        public void NormalAttackMoreThanHealth_StopsAtZero()
        {
            Character forceWielder = new ForceWielder(1, "Test ForceWielder", true, 100, 90, 5);
            Character droid = new Trooper(2, "Test Droid", false, 100, 25, 5);
            forceWielder.NormalAttack(droid);

            forceWielder.NormalAttack(droid);

            Assert.AreEqual(0, droid.Health);
        }

        /// <summary>
        /// Checks that if a character is concussed, their normal attack on the next turn does 70% of their normal damage.
        /// Since a critical hit can occur in 10% of normal attacks, there is a check for that too.
        /// </summary>
        [TestMethod]
        public void NormalAttackWhenConcussed_DoesSeventyPercentDamage()
        {
            Character bountyHunter = new BountyHunter(1, "Test BountyHunter", false, 100, 25, 5);
            Character trooper = new Trooper(2, "Test Trooper", true, 100, 25, 5);
            bountyHunter.Concuss();

            bountyHunter.NormalAttack(trooper);

            if (bountyHunter.LastAttackCriticalHit)
            {
                Assert.AreEqual(72, trooper.Health);
            }
            else
            {
                Assert.AreEqual(86, trooper.Health);
            }
        }

        /// <summary>
        /// Checks that a character who's taking damage while defending takes only half the damage.
        /// </summary>
        [TestMethod]
        public void TakeDamageWhileDefending_DoesHalfTheDamage()
        {
            Character character = new ForceWielder(1, "Test Character", true, 100, 25, 5);
            character.Defend();

            character.TakeDamage(20);

            Assert.AreEqual(90, character.Health);
        }

        /// <summary>
        /// Checks that defending also reduces the special ability cooldown.
        /// </summary>
        [TestMethod]
        public void Defend_ReducesCoolDown()
        {
            Character forceWielder = new ForceWielder(1, "Test ForceWielder", true, 100, 25, 5);
            Character bountyHunter = new BountyHunter(2, "Test BountyHunter", false, 100, 25, 5);

            forceWielder.UseSpecialAbility(bountyHunter);
            forceWielder.Defend();
            forceWielder.Defend();

            Assert.AreEqual(1, forceWielder.SpecialAbilityTurnsCooldown);
        }

        /// <summary>
        /// Checks that when the clone trooper uses their healing station and their health is already maxed out, throws a custom full health exception.
        /// </summary>
        [TestMethod]
        public void HealingStationAtFullHealth_ThrowsFullHealthException()
        {
            Character trooper = new Trooper(1, "Test Trooper", true, 100, 25, 5);
            Character droid = new Trooper(2, "Test Droid", false, 100, 25, 5);

            Assert.ThrowsException<FullHealthException>(() => trooper.UseSpecialAbility(droid));
        }

        /// <summary>
        /// Checks that while a character is on a special ability cooldown, if they try to use their special ability again a special ability on cooldown exceptoin gets thrown.
        /// </summary>
        [TestMethod]
        public void CharacterOnCooldown_ThrowsSpecialAbilityOnCooldownException()
        {
            Character bountyHunter = new BountyHunter(1, "Test BountyHunter", false, 100, 25, 5);
            Character forceWielder = new ForceWielder(2, "Test ForceWielder", true, 100, 25, 5);

            bountyHunter.UseSpecialAbility(forceWielder);

            Assert.ThrowsException<SpecialAbilityOnCooldownException>(() => bountyHunter.UseSpecialAbility(forceWielder));
        }
    }
}