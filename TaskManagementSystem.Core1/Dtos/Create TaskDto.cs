using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.Core1.Dtos
{
    public class CreateTaskDto
    {
        [Required(ErrorMessage = "Title is required")] 
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }
    }
}
