using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    public class FullHealthException : Exception
    {
        public FullHealthException(string message) : base(message)
        {
        }
    }
}
