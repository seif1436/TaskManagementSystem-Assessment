
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagementSystem.Core1.Dtos; 
using TaskManagementSystem.Core1.Entities; 
using TaskManagementSystem.Core1.Interfaces; 


namespace TaskManagementSystem.Service1
{

    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

   
  
        public async Task<IEnumerable<TaskItem>> GetAllTasksAsync(bool? isCompleted)
        {
          
            return await _repository.GetAllAsync(isCompleted, null);
        }

        public async Task<TaskItem?> GetTaskByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

     
        public async Task<TaskItem> CreateTaskAsync(CreateTaskDto taskDto)
        {
         
            if (taskDto.DueDate.HasValue && taskDto.DueDate.Value <= DateTime.UtcNow)
            {
                throw new ArgumentException("Due date must be in the future.");
            }

          
            var task = new TaskItem
            {
                Title = taskDto.Title,
                Description = taskDto.Description ?? string.Empty,
                DueDate = taskDto.DueDate,

                CreatedAt = DateTime.UtcNow,
                IsCompleted = false
            };

      
            await _repository.AddAsync(task);
            return task;
        }

     

        public async Task<TaskItem?> UpdateTaskAsync(int id, UpdateTaskDto taskDto)
        {
         
            var existingTask = await _repository.GetByIdAsync(id);
            if (existingTask == null)
            {
                return null; 
            }

       
            if (taskDto.DueDate.HasValue && taskDto.DueDate.Value <= DateTime.UtcNow)
            {
                throw new ArgumentException("Due date must be in the future.");
            }

          
            existingTask.Title = taskDto.Title;
            existingTask.Description = taskDto.Description ?? existingTask.Description;
            existingTask.DueDate = taskDto.DueDate;
            existingTask.IsCompleted = taskDto.IsCompleted;

           
            await _repository.UpdateAsync(existingTask);
            return existingTask;
        }

        public async Task DeleteTaskAsync(int id)
        {
            var existingTask = await _repository.GetByIdAsync(id);
            if (existingTask != null)
            {
                await _repository.DeleteAsync(id);
            }
           
        }

       
    }
}