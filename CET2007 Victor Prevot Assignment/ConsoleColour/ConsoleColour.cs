using System;

namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// Class for printing coloured text out to the console. 
    /// It's static, so its method is called directly.
    /// </summary>
    public static class ConsoleColour
    {
        /// <summary>
        /// Prints a line of text in the colour that is passed to it,
        /// and then resets the console colour back to the normal colour,
        /// so any text printed after it isn't affected.
        /// </summary>
        /// <param name="text">Text to print.</param>
        /// <param name="colour">The colour that the text is printed in.</param>
        public static void SwitchConsoleColour(string text, ConsoleColor colour)
        {
            Console.ForegroundColor = colour;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }
}