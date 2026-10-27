using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// Exception thrown when trying to use a special ability while it is still on cooldown.
    /// </summary>
    public class SpecialAbilityOnCooldownException : Exception
    {
        /// <summary>
        /// Creates a new SpecialAbilityOnCooldownException with a custom error message.
        /// </summary>
        /// <param name="message">Error message showing how many turns remain on cooldown.</param>
        public SpecialAbilityOnCooldownException(string message) : base(message)
        { 
        }
    }
}
