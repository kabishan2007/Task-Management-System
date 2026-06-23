


using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Task_Management_System.DTOs;
using Task_Management_System.Repositories;

namespace Task_Management_System.Service
{
    public class TaskService;

    //private readonly ITaskRepository _taskRepository;

    //private static readonly String[] validstatuses = { "ToDo", "In Progress", "Done" };
    //public TaskService(ITaskRepository taskRepository)
    //{
    //    _taskRepository = taskRepository
    //}
    //public async Task<ApiResponse<List<TaskItemResponseDto>>> GetAllTaskAsync()
    //{
    //    var tasks = await _taskRepository.GetAllTaskAsync();
    //    return ApiResponse < List<TaskItemResponseDto>.succsesResponce(task, "Task fatched succesfull");
    //}

    //public async Task<ApiResponse<TaskItemResponseDto>>GetTaskByIdAsync(int TaskId)
    //{
    //    var task = await _taskRepository.GetTaskByTaskIdAsync();
    //    if (task == null)
    //    {
    //        return ApiResponse<TaskItemResponseDto>.ErrorResponse(task,"Task not found");
    //    }
    //    return ApiResponse<TaskItemResponseDto>.successResponse(task,"Task fatched successfull")
    //}

  
        //public async Task<ApiResponse<List<TaskItemResponseDto>>>SearchTasksAsync(string name)
    //{
    //    if (string.IsNullOrWhiteSpace(string name))
    //    {
    //        return ApiResponse<List<TaskItemResponseDto>>.ErrorRasponse("Search item is required");
    //    }
    //    var tasks = await _taskRepository.SearchTaskAsync(name);
    //    return ApiResponse<List<TaskItemResponseDto>>.SuccessResponse(tasks, "search completed");
    //}











}
