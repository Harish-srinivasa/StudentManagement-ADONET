using Microsoft.Data.SqlClient;
using ADO.Models;

namespace ADO.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration
                .GetConnectionString("DefaultConnection")!;
        }

        public bool Register(User user)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"INSERT INTO Users
                (Name, DateOfBirth, Designation, Email, PasswordHash)
                VALUES
                (@Name, @DateOfBirth, @Designation, @Email, @PasswordHash)";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", user.Name);
            command.Parameters.AddWithValue("@DateOfBirth", user.DateOfBirth);
            command.Parameters.AddWithValue("@Designation", user.Designation);
            command.Parameters.AddWithValue("@Email", user.Email);
            command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);

            connection.Open();

            return command.ExecuteNonQuery() > 0;
        }

        public User? GetByEmail(string email)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = "SELECT * FROM Users WHERE Email = @Email";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Email", email);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new User
                {
                    UserId = Convert.ToInt32(reader["UserId"]),
                    Name = reader["Name"].ToString()!,
                    DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]),
                    Designation = reader["Designation"].ToString()!,
                    Email = reader["Email"].ToString()!,
                    PasswordHash = reader["PasswordHash"].ToString()!,
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                };
            }

            return null;
        }
    }
}