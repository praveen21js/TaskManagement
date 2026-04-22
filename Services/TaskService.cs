using TaskManagement.DTOs;
using TaskManagement.Models;
using TaskManagement.Repositories.Interfaces;
using TaskManagement.Services.Interfaces;
using TaskStatus = TaskManagement.Enums.TaskStatus;

namespace TaskManagement.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repo;

        public TaskService(ITaskRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<TaskResponseDto>> GetAllTasks()
        {
            var tasks = await _repo.GetAllAsync();

            return tasks.Select(t => new TaskResponseDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = (TaskStatus)t.Status,
                Priority = t.Priority,
                CreatedDate = t.CreatedDate
            }).ToList();
        }

        public async Task<TaskResponseDto> GetTaskById(int id)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null) return null;

            return new TaskResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = (TaskStatus)task.Status,
                Priority = task.Priority,
                CreatedDate = task.CreatedDate
            };
        }

        public async Task<TaskResponseDto> CreateTask(CreateTaskDto dto)
        {
            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                Status = (System.Threading.Tasks.TaskStatus)TaskStatus.Pending
            };

            var created = await _repo.AddAsync(task);

            return new TaskResponseDto
            {
                Id = created.Id,
                Title = created.Title,
                Description = created.Description,
                Status = (TaskStatus)created.Status,
                Priority = created.Priority,
                CreatedDate = created.CreatedDate
            };
        }

        public async Task<bool> UpdateTask(int id, UpdateTaskDto dto)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null) return false;

            task.Title = dto.Title ?? task.Title;
            task.Description = dto.Description ?? task.Description;
            task.Status = (System.Threading.Tasks.TaskStatus)dto.Status;
            task.Priority = dto.Priority;

            await _repo.UpdateAsync(task);
            return true;
        }

        public async Task<bool> DeleteTask(int id)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null) return false;

            await _repo.DeleteAsync(task);
            return true;
        }
    }
}