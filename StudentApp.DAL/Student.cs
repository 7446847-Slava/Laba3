using System;

namespace StudentApp.DAL
{
    [Serializable]
    public class Student
    {
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public int Course { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public bool HasServedInArmy { get; set; }
        public string MilitaryId { get; set; } = string.Empty;

        public override string ToString()
        {
            string served = HasServedInArmy ? $"Так (ВК: {MilitaryId})" : "Ні";
            return $"{LastName} {FirstName} (Курс: {Course}, ID: {StudentId}, Служив: {served})";
        }
    }
}