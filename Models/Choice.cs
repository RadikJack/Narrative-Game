namespace Narrative_Game.Models
{
    internal class Choice
    {
        public required string Text { get; set; }
        public required string NextId { get; set; }
        public string? Flag { get; set; }
        public string? Trigger { get; set; }
    }
}