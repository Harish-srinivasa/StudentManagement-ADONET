using Microsoft.Data.SqlClient;
using ADO.Models;

namespace ADO.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly string _connectionString;

        public StudentRepository(IConfiguration configuration)
        {
            _connectionString = configuration
                .GetConnectionString("DefaultConnection")!;
        }

        // READ ALL STUDENTS
        public List<Student> GetAll()
        {
            List<Student> students = new List<Student>();

            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = "SELECT * FROM Students ORDER BY StudentId";

            using SqlCommand command =
                new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                students.Add(MapStudent(reader));
            }

            return students;
        }

        // READ STUDENT BY ID
        public Student? GetById(int id)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query =
                "SELECT * FROM Students WHERE StudentId = @Id";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapStudent(reader);
            }

            return null;
        }

        // CREATE STUDENT
        public bool Create(Student student)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"INSERT INTO Students
                (Name, DateOfBirth, Email, Department,
                 YearOfStudy, CreatedBy)
                VALUES
                (@Name, @DateOfBirth, @Email, @Department,
                 @YearOfStudy, @CreatedBy)";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", student.Name);
            command.Parameters.AddWithValue("@DateOfBirth", student.DateOfBirth);
            command.Parameters.AddWithValue("@Email", student.Email);
            command.Parameters.AddWithValue("@Department", student.Department);
            command.Parameters.AddWithValue("@YearOfStudy", student.YearOfStudy);
            command.Parameters.AddWithValue("@CreatedBy", student.CreatedBy);

            connection.Open();

            return command.ExecuteNonQuery() > 0;
        }

        // UPDATE STUDENT
        public bool Update(Student student)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"UPDATE Students SET
                Name = @Name,
                DateOfBirth = @DateOfBirth,
                Email = @Email,
                Department = @Department,
                YearOfStudy = @YearOfStudy,
                UpdatedAt = SYSDATETIME()
                WHERE StudentId = @Id";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", student.StudentId);
            command.Parameters.AddWithValue("@Name", student.Name);
            command.Parameters.AddWithValue("@DateOfBirth", student.DateOfBirth);
            command.Parameters.AddWithValue("@Email", student.Email);
            command.Parameters.AddWithValue("@Department", student.Department);
            command.Parameters.AddWithValue("@YearOfStudy", student.YearOfStudy);

            connection.Open();

            return command.ExecuteNonQuery() > 0;
        }

        // DELETE STUDENT
        public bool Delete(int id)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query =
                "DELETE FROM Students WHERE StudentId = @Id";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            connection.Open();

            return command.ExecuteNonQuery() > 0;
        }

        // MAP DATABASE RECORD TO STUDENT OBJECT
        private Student MapStudent(SqlDataReader reader)
        {
            return new Student
            {
                StudentId = Convert.ToInt32(reader["StudentId"]),
                Name = reader["Name"].ToString()!,
                DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]),
                Email = reader["Email"].ToString()!,
                Department = reader["Department"].ToString()!,
                YearOfStudy = Convert.ToInt32(reader["YearOfStudy"]),
                CreatedBy = Convert.ToInt32(reader["CreatedBy"]),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                UpdatedAt = reader["UpdatedAt"] == DBNull.Value
                    ? null
                    : Convert.ToDateTime(reader["UpdatedAt"])
            };
        }
    }
}