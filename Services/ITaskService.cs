using TaskManagement.DTOs;

namespace TaskManagement.Services.Interfaces
{
    public interface ITaskService
    {
        Task<List<TaskResponseDto>> GetAllTasks();
        Task<TaskResponseDto> GetTaskById(int id);
        Task<TaskResponseDto> CreateTask(CreateTaskDto dto);
        Task<bool> UpdateTask(int id, UpdateTaskDto dto);
        Task<bool> DeleteTask(int id);
    }
}