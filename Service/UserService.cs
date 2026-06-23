using Task_Management_System.DTOs;
using Task_Management_System.Models;
using Task_Management_System.Repositorie;
using Task_Management_System.Repositories;

namespace Task_Management_System.Service
{
    public class UserService
    {
        private readonly IUserRepository _UserRepository;
        public UserService(IUserRepository userRepository)
        {
            _UserRepository = userRepository;
        }
        public List<User> GetAllUsers()
        {
            return _UserRepository.GetAllUsers();
        }
        public User GetUserById(int id)
        {
            var user = _UserRepository.GetUserById(id);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            return user;
        }
        public User CreateUser(User user)
        {
            if (string.IsNullOrWhiteSpace(user.UserName))
            {
                throw new Exception("User name is required.");
            }

            if (string.IsNullOrWhiteSpace(user.Email))
            {
                throw new Exception("Email is required.");
            }
            var existingUser = _userRepository.GetUserByEmail(user.Email);

            if (existingUser = null)
            {
                throw new Exception("Email already exists.");
            }
        }








    }
}
