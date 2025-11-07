using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementSystem.Core1.Entities;

namespace TaskManagementSystem.Core1.Interfaces
{
    public interface ITaskRepository
    {

        Task<IEnumerable<TaskItem>> GetAllAsync(bool? isCompleted, string? sortBy = null);
        Task<TaskItem?> GetByIdAsync(int id);
        Task AddAsync(TaskItem task);
        Task UpdateAsync(TaskItem task);
        Task DeleteAsync(int id);
    }

}
