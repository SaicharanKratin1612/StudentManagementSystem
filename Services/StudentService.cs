using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using System.Collections.Generic;

namespace StudentManagementSystem.Services
{
    public class StudentService
    {
        private readonly StudentRepository _repository;

        public StudentService()
        {
            _repository = new StudentRepository();
        }

        public void AddStudent(Student student)
        {
            _repository.AddStudent(student);
        }

        public List<Student> GetAllStudents()
        {
            return _repository.GetStudents();
        }
    }
}
