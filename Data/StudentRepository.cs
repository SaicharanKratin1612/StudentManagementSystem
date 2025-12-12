using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace StudentManagementSystem.Data
{
    public class StudentRepository
    {
        private readonly DatabaseContext _context;

        public StudentRepository()
        {
            _context = new DatabaseContext();
        }

        public void AddStudent(Student student)
        {
            using var conn = _context.GetConnection();
            conn.Open();

            var query = "INSERT INTO Students (Name, Age, Email, Course) VALUES (@Name, @Age, @Email, @Course)";
            using var cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name", student.Name);
            cmd.Parameters.AddWithValue("@Age", student.Age);
            cmd.Parameters.AddWithValue("@Email", student.Email);
            cmd.Parameters.AddWithValue("@Course", student.Course);

            cmd.ExecuteNonQuery();
        }

        public List<Student> GetStudents()
        {
            var students = new List<Student>();

            using var conn = _context.GetConnection();
            conn.Open();

            var query = "SELECT * FROM Students";
            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                students.Add(new Student
                {
                    StudentId = (int)reader["StudentId"],
                    Name = reader["Name"].ToString(),
                    Age = (int)reader["Age"],
                    Email = reader["Email"].ToString(),
                    Course = reader["Course"].ToString()
                });
            }

            return students;
        }
    }
}
