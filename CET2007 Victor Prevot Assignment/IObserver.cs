using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// Interface for the observers that want to be notified about duel events.
    /// Any class that implements it can be registered with a Duel and then the class will receive every event the duel broadcasts.
    /// </summary>
    public interface IObserver
    {
        /// <summary>
        /// Name of the observer for identification when registering it.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Called by the duel whenever some event happens.
        /// </summary>
        /// <param name="message">The description of the duel event.</param>
        void Update(string message);
    }
}
