

using Task_Management_System.DTOs;

namespace Task_Management_System.TaskService
{
    public interface ITaskService
    {
        Task AddTask();
        Task ChangeStatus(int id, ChangeStatusDto dto);
        Task DeleteTask(int id);
        Task GetAllTasks();
        Task GetTaskById(int id);
        Task UpdateTask(int id);
    }
}
