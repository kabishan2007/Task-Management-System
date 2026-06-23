using Task_Management_System.DTOs;

namespace Task_Management_System.Repositorie
{
    public interface ITaskRepository
    {
        List<TaskItemResponseDto> GetAllTasks();
        TaskItemResponseDto GetTaskById(int taskId);
        List<TaskItemResponseDto> SearchTasks(string name);
        int AddTasak(string title, string Description, string Status, int UserId);
        bool UpdateTask(int TaskId, string title, string Description, string status, int UserId);
        bool ChangeStatus(int TaskId, string Status);
        bool DeleteTasak(int taskId);
        bool TaskExists(int TaskId);


    }
}
