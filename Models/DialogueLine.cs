namespace Narrative_Game.Models
{
    internal class DialogueLine
    {
        public string Name { get; set; }
        public string Text { get; set; }
        public ConsoleColor Color { get; set; }

        public DialogueLine(string name, string text, ConsoleColor color = ConsoleColor.White)
        {
            Name = name;
            Text = text;
            Color = color;
        }
    }
}