using System.ComponentModel.DataAnnotations;
using TaskManagement.Enums;
using TaskStatus = TaskManagement.Enums.TaskStatus;

namespace TaskManagement.DTOs
{
    public class CreateTaskDto
    {
        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public TaskPriority Priority { get; set; }
    }
}