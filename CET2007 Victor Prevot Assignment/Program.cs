namespace CET2007_Victor_Prevot_Assignment
{
    /// <summary>
    /// Entry point of the Duel application. It only creates the game and starts it. Kept minimal.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Starts the program. Creates a game which runs it's own menu.
        /// </summary>
        /// <param name="args">Command line arguments.</param>
        static void Main(string[] args)
        {
            Game game = new Game();
            game.Run();
        }
    }
}
