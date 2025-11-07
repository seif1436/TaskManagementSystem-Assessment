
using TaskManagementSystem.Core1.Dtos;
using TaskManagementSystem.Core1.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace TaskManagementSystem.Core1.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskItem>> GetAllTasksAsync(bool? isCompleted);

  
        Task<TaskItem?> GetTaskByIdAsync(int id);

        Task<TaskItem> CreateTaskAsync(CreateTaskDto taskDto);


        Task<TaskItem?> UpdateTaskAsync(int id, UpdateTaskDto taskDto);

        Task DeleteTaskAsync(int id);
    }
}