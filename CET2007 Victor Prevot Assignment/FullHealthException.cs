using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// Exception thrown when trying to heal a character whose health is already full.
    /// </summary>
    public class FullHealthException : Exception
    {
        /// <summary>
        /// Creates a new FullHealthException with a custom error message.
        /// </summary>
        /// <param name="message">Error message describing why the heal failed.</param>
        public FullHealthException(string message) : base(message)
        {
        }
    }
}
