using Task_Management_System.DTOs;
using Task_Management_System.Models;

namespace Task_Management_System.Repositorie
{
    public interface IUserRepository
    {
        List<User> GetAllUsers();
        User GetUserById(int userid);
        int CreateUser(string UserName, string Email);
        bool EmailExists (string Email);
        bool UserExists(int userId);
        UserWithTasksDto GetUserWithTasks(int userId);



    }
}
