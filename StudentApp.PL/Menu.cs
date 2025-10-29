using StudentApp.BLL;
using StudentApp.DAL;
using System;
using System.Collections.Generic;

namespace StudentApp.PL
{
    public class Menu
    {
        private StudentService _studentService = new StudentService();

        public void MainMenu()
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n--- МЕНЮ СТУДЕНТІВ ---");
                Console.WriteLine("1. Додати нового студента");
                Console.WriteLine("2. Показати всіх студентів");
                Console.WriteLine("3. Показати студентів 5-го курсу, що служили");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        AddStudent();
                        break;
                    case "2":
                        ShowAllStudents();
                        break;
                    case "3":
                        ShowArmyStudents();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            }
        }

        private void AddStudent()
        {
            try
            {
                Student s = new Student();
                Console.Write("Прізвище: ");
                s.LastName = Console.ReadLine() ?? "";
                Console.Write("Ім'я: ");
                s.FirstName = Console.ReadLine() ?? "";
                Console.Write("Курс (1-6): ");
                s.Course = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Номер студентського: ");
                s.StudentId = Console.ReadLine() ?? "";
                Console.Write("Служив в армії? (y/n): ");
                s.HasServedInArmy = (Console.ReadLine() ?? "n").ToLower() == "y";
                
                if (s.HasServedInArmy)
                {
                    Console.Write("Номер військового квитка: ");
                    s.MilitaryId = Console.ReadLine() ?? "";
                }

                _studentService.AddStudent(s);
                Console.WriteLine(">>> Студента успішно додано!");
            }
            
            catch (ValidationException ex) 
            {
                Console.WriteLine($"!!! Помилка валідації: {ex.Message}");
            }
            
            catch (Exception ex)
            {
                Console.WriteLine($"!!! Сталася загальна помилка: {ex.Message}");
            }
        }

        private void ShowAllStudents()
        {
            Console.WriteLine("\n--- Список всіх студентів ---");
            List<Student> students = _studentService.GetAllStudents();
            if (students.Count == 0)
            {
                Console.WriteLine("Список порожній. (Файл 'students.json')");
                return;
            }
            foreach (var s in students)
            {
                Console.WriteLine(s.ToString());
            }
        }

        private void ShowArmyStudents()
        {
            Console.WriteLine("\n--- Студенти 5-го курсу, що служили ---");
            List<Student> students = _studentService.GetFifthYearArmyStudents();
            
            Console.WriteLine($"Знайдено: {students.Count} студент(ів)");
            
            if (students.Count == 0) return;

            foreach (var s in students)
            {
                Console.WriteLine(s.ToString());
            }
        }
    }
}