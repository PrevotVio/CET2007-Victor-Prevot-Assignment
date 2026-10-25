using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    public class SpecialAbilityOnCooldownException : Exception
    {
        public SpecialAbilityOnCooldownException(string message) : base(message)
        { 
        }
    }
}
