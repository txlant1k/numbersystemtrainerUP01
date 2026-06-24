using System.Collections.Generic;

namespace NumberSystemsTrainer.Models
{
    public class TheoryItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Content { get; set; }
        public string TargetSystem { get; set; }
        public List<string> ImageName { get; set; } = new List<string>();
    }
}
