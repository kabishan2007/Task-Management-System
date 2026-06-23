
using Task_Management_System.DTOs;



namespace Task_Management_System.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly string _ConnectionString;
        private const string selectTaskWithUserSql = @"
               SELECT t.TaskId,t.Title,t,Description,t.status,t.CreateDate,t.UserId,U.UserName
               FROM  Tasks t
               INNER JOIN User u ON t.UserId=u.UserId";


        public TaskRepository(IConfiguration configuration)
        {
            _ConnectionString = configuration.GetConnectionString("DefaultConnection")
                throw new InvalidOperationException("Connection String 'DefaultConnection'not found");

        }
        public List<TaskItemResponseDto> GetAllTasks()
        {
            var Sql = selectTaskWithUserSql;
            return ExecuteTaskListQuery(Sql);
        }






    }
}











