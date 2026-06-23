using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Task_Management_System.DTOs
{
    public class CreateUserDto
    {
  
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;


    }


        
        
}
