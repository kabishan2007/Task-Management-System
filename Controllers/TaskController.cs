using System.Threading.Tasks;
using MediaBrowser.Model.Dto;
using Microsoft.AspNetCore.Mvc;
using Task_Management_System.DTOs;
using Task_Management_System.Models;
using Task_Management_System.TaskService;

namespace Task_Management_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }



    
        private static List<TaskItem> tasks = new();

        [HttpGet]
        public IActionResult GetAllTasks()
        {
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public IActionResult GetbyTaskId(int id)
        {
            tasks = null;

            return Ok(tasks);
        }

        [HttpPost]
        public IActionResult CreateTask(TaskItem task)
        {
            tasks.Add(task);

            return Ok(task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, UpdateTaskItemDto dto)
        {
            var result = await _taskService.UpdateTask();

            if (result != null)
            {
                return NotFound(result);
            }
            return Ok(result);
            

        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> ChangeStatus(int id, ChangeStatusDto dto)
        {
            var result =await _taskService.ChangeStatus(id,dto);

            if (result== null)
                return NotFound();


            return Ok(result);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTask(int id)
        {
           

            if (task == null)
                return NotFound();

            tasks.Remove(task);

            return Ok("Deleted Successfully");
        }

        [HttpGet("search")]
        public IActionResult Search(string name)
        {
            var result = tasks
                .Where(x => x.Title.Contains(name ?? "",
                StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(result);
        }
    }



}

  

  
     





    

