using System.Collections.Generic;
using System.Linq; 
using System.Threading.Tasks;
using TaskManagementSystem.Core1.Entities;
using TaskManagementSystem.Core1.Interfaces;
using TaskManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore; 

namespace TaskManagementSystem.Infrastructure.Repository_Implementation
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;

        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskItem>> GetAllAsync(bool? isCompleted, string? sortBy = null)
        {
            var query = _context.Tasks.AsQueryable();

         
            if (isCompleted.HasValue)
            {
          
                query = query.Where(t => t.IsCompleted == isCompleted.Value);
            }

            if (!string.IsNullOrEmpty(sortBy) && sortBy.ToLower() == "duedate")
            {
                query = query.OrderBy(t => t.DueDate);
            }
            else
            {
                query = query.OrderByDescending(t => t.CreatedAt);
            }

          
            return await query.ToListAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(int id) =>
            await _context.Tasks.FindAsync(id);

        public async Task AddAsync(TaskItem task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TaskItem task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }
    }
}