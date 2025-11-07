using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.Core1.Dtos
{
    public class UpdateTaskDto
    {
       
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

     
        public bool IsCompleted { get; set; }
    }
}
