
using System.Data.SqlClient;
using Task_Management_System.Repositorie;

namespace Task_Management_System.Repositories
{
    public class UserRepository;
    private readonly string _connectionString;
    public UserRepository (IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefultConnection");
    }

    private SqlConnection CreateConnection()
    {
        var connection = new SqlConnection(_connectionString);
        connection.Open();
        return connection;
    }
    public List<User> GetAllUsers()

    {
        var Users = new List<User>();
        const string sql = @"
            SELECT UserId , UserName,Email"
    }


}

   
