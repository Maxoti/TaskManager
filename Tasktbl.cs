using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models
{
    public class Tasktbl
    {
        [Key]
        public int Id { get; set; }

        public string? Title { get; set; }
        public string? Description { get; set; }
        public bool IsComplete { get; set; }
    }
}
