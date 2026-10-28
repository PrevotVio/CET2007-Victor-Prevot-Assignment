using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    public class DuelLogObserver : IObserver
    {
        public string Name { get; private set; }
        
        public DuelLogObserver(string name)
        {
            Name = name;
        }

        public void Update(string message)
        {
            Logger.GetInstance().Log(message);
        }
    }
}
