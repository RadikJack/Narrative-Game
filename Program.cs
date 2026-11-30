using Narrative_Game.Models;

namespace Narrative_Game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Character protagonist = new Character();
            Console.WriteLine(protagonist.Name);
            while (true)
            {
                string name = Console.ReadLine() ?? "";

                if (!string.IsNullOrEmpty(name) && !name.All(char.IsWhiteSpace))
                {
                    protagonist.Name = name;
                    break;
                }
                else
                {
                    break;
                }
            }
            Console.WriteLine(protagonist.Name);
        }
    }
}