namespace Narrative_Game.Models
{
    internal class Scene
    {
        public string Id { get; set; }
        public DialogueLine[] Lines { get; set; }
        public Choice[] Choices { get; set; }

    }
}