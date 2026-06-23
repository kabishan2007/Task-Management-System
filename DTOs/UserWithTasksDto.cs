namespace Task_Management_System.DTOs
{
    public class UserWithTasksDto
    {
        public int Id { get; set; }
        public string Namw   { get; set; }
        public string Email { get; set; }
        public List<TaskItemResponseDto> Tasks { get; set; }



    }
}
