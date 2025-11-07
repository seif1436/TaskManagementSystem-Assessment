using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TaskManagementSystem.Core1.Entities;
using TaskManagementSystem.Infrastructure.Persistence;
using TaskManagementSystem.Infrastructure.Repository_Implementation;
using Xunit; 
using System.Linq;

namespace TaskManagementSystem.Tests
{
    public class TaskRepositoryTests
    {
        
        private AppDbContext GetInMemoryDbContext()
        {
          
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString()) 
                .Options;

            var dbContext = new AppDbContext(options);
            dbContext.Database.EnsureCreated(); 
            return dbContext;
        }

     
        [Fact] 
        public async Task AddAsync_Should_AddTask_To_Database()
        {
            // - (Arrange) ---
           

            var dbContext = GetInMemoryDbContext();

          
            var repository = new TaskRepository(dbContext);

            var newTask = new TaskItem
            {
                Title = "Test Task",
                Description = "Test Description",
                
            };

            // --- 2 (Act) ---
           
            await repository.AddAsync(newTask);

            // --- 3 (Assert) ---
           
            Assert.Equal(1, dbContext.Tasks.Count());

            Assert.Equal("Test Task", dbContext.Tasks.First().Title);
        }
    }
}