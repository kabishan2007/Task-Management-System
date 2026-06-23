
using Task_Management_System.DTOs;
using Task_Management_System.Models;

namespace Task_Management_System.Service
{
    public interface IUserService
    {
         ApiResponse<List<User>> GetAllUsers();
         ApiResponse<User> GetUserbById(int id);
         ApiResponse<User> AddUser(CreateUserDto dto);
         ApiResponse<UserWithTaskDto> GetUserWithTasks(int Id);
    }
}
