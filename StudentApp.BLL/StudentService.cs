using StudentApp.DAL;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentApp.BLL
{
    public class StudentService
    {
        private StudentContext _context;
    
        private string _dbPath = "students.json";

        public StudentService()
        {
            _context = new StudentContext(_dbPath);
        }

        public void AddStudent(Student student)
        {
            
            if (student.Course < 1 || student.Course > 6)
            {
                throw new ValidationException("Курс має бути в діапазоні [1, 6].");
            }
            if (string.IsNullOrWhiteSpace(student.LastName) || string.IsNullOrWhiteSpace(student.FirstName))
            {
                throw new ValidationException("Ім'я та Прізвище не можуть бути порожніми.");
            }
            if (student.HasServedInArmy && string.IsNullOrWhiteSpace(student.MilitaryId))
            {
                 throw new ValidationException("Номер військового квитка має бути заповнений, якщо студент служив.");
            }

            
            List<Student> students = _context.GetAllStudents();
            students.Add(student);
            _context.SaveChanges(students);
        }

        public List<Student> GetAllStudents()
        {
            return _context.GetAllStudents();
        }

        
        public List<Student> GetFifthYearArmyStudents()
        {
            List<Student> allStudents = _context.GetAllStudents();
            
            
            List<Student> filteredStudents = allStudents
                .Where(s => s.Course == 5 && s.HasServedInArmy)
                .ToList();
                
            return filteredStudents;
        }
    }
}