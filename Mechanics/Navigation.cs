using Narrative_Game.Models;

namespace Narrative_Game.Mechanics
{
    internal static class Navigation
    {
        public static Scene? GetScene(List<Scene> story, string id)
        {
            foreach (Scene scene in story)
            {
                if (scene.Id == id)
                {
                    return scene;
                }
            }
            return null;
        }

        public static int GetChoice(int totalChoices)
        {
            while (true)
            {
                char input = Console.ReadKey(true).KeyChar;
                if (int.TryParse(input.ToString(), out int choice) && choice >= 1 && choice <= totalChoices)
                {
                    return choice - 1;
                }
            }
        }
    }
}