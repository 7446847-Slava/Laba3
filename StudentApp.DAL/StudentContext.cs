using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace StudentApp.DAL
{
    public class StudentContext
    {
        private readonly string _filePath;

        public StudentContext(string filePath)
        {
            _filePath = filePath;
            if (!File.Exists(_filePath))
            {
                SaveChanges(new List<Student>());
            }
        }

        public List<Student> GetAllStudents()
        {
            string jsonString = File.ReadAllText(_filePath);
            if (string.IsNullOrEmpty(jsonString))
            {
                return new List<Student>();
            }
        
            return JsonSerializer.Deserialize<List<Student>>(jsonString)!;
        }

        public void SaveChanges(List<Student> students)
        {
            string jsonString = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, jsonString);
        }
    }
}