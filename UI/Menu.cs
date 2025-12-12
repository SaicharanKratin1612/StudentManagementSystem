using StudentManagementSystem.Models;
using StudentManagementSystem.Services;
using System;

namespace StudentManagementSystem.UI
{
    public static class Menu
    {
        private static StudentService _service = new StudentService();

        public static void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("\n===== Student Management System =====");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. View Students");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddStudentUI();
                        break;
                    case "2":
                        ViewStudentsUI();
                        break;
                    case "3":
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        private static void AddStudentUI()
        {
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Age: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            Console.Write("Enter Course: ");
            string course = Console.ReadLine();

            _service.AddStudent(new Student { Name = name, Age = age, Email = email, Course = course });

            Console.WriteLine("Student added successfully!");
        }

        private static void ViewStudentsUI()
        {
            var students = _service.GetAllStudents();

            Console.WriteLine("\n===== Students List =====");
            foreach (var s in students)
            {
                Console.WriteLine($"{s.StudentId} | {s.Name} | {s.Age} | {s.Email} | {s.Course}");
            }
        }
    }
}
