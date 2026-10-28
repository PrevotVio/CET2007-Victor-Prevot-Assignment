using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    public interface IObserver
    {
        string Name { get; }
        void Update(string message);
    }
}
