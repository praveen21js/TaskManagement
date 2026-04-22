using System.ComponentModel.DataAnnotations;
using TaskManagement.Enums;
using TaskStatus = System.Threading.Tasks.TaskStatus;

namespace TaskManagement.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        public string Description { get; set; }

        public TaskStatus Status { get; set; }

        public TaskPriority Priority { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}