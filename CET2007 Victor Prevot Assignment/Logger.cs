using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// Singleton logger class that writes duel events and combat messages to a text file.
    /// </summary>
    public class Logger
    {
        /// <summary>Single static instance of the Logger.</summary>
        private static Logger instance;

        /// <summary>
        /// Private constructor to prevent creating new instances from outside the class.
        /// </summary>
        private Logger() { }

        /// <summary>
        /// Gets the shared singleton instance of Logger, creating it if it doesn't exist yet.
        /// </summary>
        /// <returns>The single Logger instance.</returns>
        public static Logger GetInstance()
        {
            if (instance == null)
            {
                instance = new Logger();
            }
            return instance;
        }

        /// <summary>
        /// Adds a timestamped message to the duel_log.txt file. Catches any file IO or unexpected errors so the game doesn't crash.
        /// </summary>
        /// <param name="message">Message text to write to the log file.</param>
        public void Log(string message)
        {
            StreamWriter writer = null;

            try
            {
                writer = new StreamWriter("duel_log.txt", true);
                writer.WriteLine("[LOG - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] " + message);
            }
            catch (IOException e)
            {
                Console.WriteLine($"Logging failed. Reason: {e.Message}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Unexpected error. Reason: {e.Message}");
            }
            finally
            {
                if (writer != null)
                {
                    writer.Close();
                }
            }
        }
    }
}
