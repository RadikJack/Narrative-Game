using Narrative_Game.Models;

namespace Narrative_Game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Character protagonist = new Character();
            while (true)
            {
                protagonist.Name = Console.ReadLine() ?? "";

                if (!string.IsNullOrEmpty(protagonist.Name) && !protagonist.Name.All(char.IsWhiteSpace))
                {
                    break;
                }
            }
        }
    }
}