using System.ComponentModel.DataAnnotations;

namespace TODO_WEB_API.Models
{
    public class TodoModels
    {
        [Key]
        public int Id {  get; set; }

        public string? Title { get; set; } 

        public string? Description { get; set; }

        [Required]
        public bool IsCompleted { get; set; }
    }
}
