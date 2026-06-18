using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Task_Management.Models;
using Task_Management.Services;

namespace Task_Management.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // Get All Tasks (Admin & User)
        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public IActionResult GetAll()
        {
            return Ok(_taskService.GetAll());
        }

        // Get Task By Id (Admin & User)
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public IActionResult GetById(int id)
        {
            var task = _taskService.GetById(id);

            if (task == null)
                return NotFound(new { Message = "Task Not Found" });

            return Ok(task);
        }

        // Create Task (Admin & User)
        [HttpPost]
        [Authorize(Roles = "Admin,User")]
        public IActionResult Add(TaskItem task)
        {
            return Ok(_taskService.Add(task));
        }

        // Update Task (Admin & User)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,User")]
        public IActionResult Update(int id, TaskItem task)
        {
            var updatedTask = _taskService.Update(id, task);

            if (updatedTask == null)
                return NotFound(new { Message = "Task Not Found" });

            return Ok(updatedTask);
        }

        // Delete Task (Admin Only)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            bool deleted = _taskService.Delete(id);

            if (!deleted)
                return NotFound(new { Message = "Task Not Found" });

            return Ok(new
            {
                Message = "Task Deleted Successfully"
            });
        }
    }
}