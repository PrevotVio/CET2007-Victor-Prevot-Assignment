using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// Observer that writes every duel event to the duel log file.
    /// Passes each message that it receives to the Logger class, which then saves it to duel_log.txt.
    /// </summary>
    public class DuelLogObserver : IObserver
    {
        /// <summary>
        /// Name of the observer for identification when registering it.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Creates a new duel log observer with the given name.
        /// </summary>
        /// <param name="name">Name used for identification.</param>
        public DuelLogObserver(string name)
        {
            Name = name;
        }

        /// <summary>
        /// Called by the duel whenever some event happens and logs into duel_log.txt.
        /// </summary>
        /// <param name="message">The description of the duel event.</param>
        public void Update(string message)
        {
            Logger.GetInstance().Log(message);
        }
    }
}
