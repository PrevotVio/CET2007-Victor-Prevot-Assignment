using Microsoft.VisualStudio.TestTools.UnitTesting;
using CET2007_Victor_Prevot_Assignment;
using System;

namespace CET2007_Victor_Prevot_Assignment.UnitTests
{
    /// <summary>
    /// Unit tests for the CharacterFactory class.
    /// </summary>
    [TestClass]
    public class CharacterFactoryTests
    {
        /// <summary>
        /// Checks that creating a character of an unknown type throws an argument exception.
        /// </summary>
        [TestMethod]
        public void CreateCharacterOfUnknownType_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() => CharacterFactory.CreateCharacter("Unknown", 1, "Test Character", true, 100, 25, 5));
        }

        /// <summary>
        /// Checks that creating a character returns the correct character type name.
        /// </summary>
        [TestMethod]
        public void CreateCharacter_ReturnsCharacterTypeName()
        {
            Character character = CharacterFactory.CreateCharacter("ForceWielder", 1, "Test Character", true, 100, 25, 5);

            Assert.AreEqual("Jedi", character.GetCharacterTypeName());
        }
    }
}