using Narrative_Game.Mechanics;
using Narrative_Game.Models;
using Narrative_Game.Narration;

namespace Narrative_Game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Character protagonist = new Character();
            Console.WriteLine("Enter your character's name");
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
            Console.Clear();

            List<Scene> scenes = Story.CompleteStory(protagonist.Name);
            Scene? currentScene = Navigation.GetScene(scenes, "tavern_01");
            
            while (currentScene != null)
            {
                foreach (DialogueLine line in currentScene.Lines)
                {
                    Console.ForegroundColor = line.Color;
                    Console.WriteLine($"{line.Name}:\n{line.Text}");
                    Console.ResetColor();
                    Console.ReadKey(true);
                }

                foreach (Choice choice in currentScene.Choices)
                {
                    Console.WriteLine($"{choice.Text}");
                }

                if (currentScene.isEnding)
                {
                    break;
                }

                currentScene = Navigation.GetScene(scenes, currentScene.Choices[Navigation.GetChoice(currentScene.Choices.Length)].NextId);
                Console.Clear();                
            }

            Console.WriteLine("Congratulations! You've reached the end of the current build. The storuy will continue in the next update.");
        }
    }
}