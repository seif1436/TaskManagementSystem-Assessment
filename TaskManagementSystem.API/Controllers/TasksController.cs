using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Core1.Entities;
using TaskManagementSystem.Core1.Interfaces;

using TaskManagementSystem.Core1.Dtos;

namespace TaskManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _service;

        public TasksController(ITaskService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool? isCompleted)
        {
            var tasks = await _service.GetAllTasksAsync(isCompleted);
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
           
            var task = await _service.GetTaskByIdAsync(id);
            if (task == null) return NotFound();
            return Ok(task);
        }

 
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTaskDto taskDto)
        {
           
            var createdTask = await _service.CreateTaskAsync(taskDto);


            return CreatedAtAction(nameof(GetById), new { id = createdTask.Id }, createdTask);
        }

      
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto taskDto)
        {
       
            if (id != taskDto.Id) return BadRequest("ID mismatch between URL and body.");

         
            var updatedTask = await _service.UpdateTaskAsync(id, taskDto);

            
            if (updatedTask == null) return NotFound();

            return Ok(updatedTask);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
          
            await _service.DeleteTaskAsync(id);
            return NoContent();
        }
    }
}