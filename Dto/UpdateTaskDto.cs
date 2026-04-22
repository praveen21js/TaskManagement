using TaskManagement.Enums;
using TaskStatus = TaskManagement.Enums.TaskStatus;

namespace TaskManagement.DTOs
{
    public class UpdateTaskDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public TaskStatus Status { get; set; }

        public TaskPriority Priority { get; set; }
    }
}