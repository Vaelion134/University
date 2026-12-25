using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace University
{
    public class Student : INotifyPropertyChanged
    {
        public string FullName { get; set; }
        public string Group { get; set; }
        public string Speciality { get; set; }
        public string Phone { get; set; }

        private readonly Dictionary<string, int> grades = Data.Subjects.ToDictionary(s => s, s => 4);

        public int this[string subject]
        {
            get => grades[subject];
            set { grades[subject] = Math.Clamp(value, 2, 5); Notify(); }
        }

        public int Math1 { get => this[Data.Subjects[0]]; set => this[Data.Subjects[0]] = value; }
        public int Programming { get => this[Data.Subjects[1]]; set => this[Data.Subjects[1]] = value; }
        public int Databases { get => this[Data.Subjects[2]]; set => this[Data.Subjects[2]] = value; }
        public int English { get => this[Data.Subjects[3]]; set => this[Data.Subjects[3]] = value; }
        public double Average => grades.Values.Average();

        public event PropertyChangedEventHandler PropertyChanged;
        private void Notify() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(""));
    }
    public class Teacher
    {
        public string FullName { get; set; }
        public string Department { get; set; }
        public string Position { get; set; }
        public string Phone { get; set; }
    }
    public class GradeRow
    {
        public Student Student { get; set; }
        public int Grade { get; set; }
    }
    public static class Data
    {
        public static string[] Subjects = { "Математика", "Программирование", "Базы данных", "Английский" };
        public static List<Student> Students = new List<Student>
        {
            new Student { FullName="Васильев Кирилл", Group="ИСП-31", Speciality="Информационные системы", Phone="+7 900 000-30-01", Math1=5, Programming=5, Databases=4, English=5 },
            new Student { FullName="Григорьева Софья", Group="ИСП-31", Speciality="Информационные системы", Phone="+7 900 000-30-02", Math1=3, Programming=5, Databases=3, English=4 },
            new Student { FullName="Дмитриев Егор", Group="ИСП-32", Speciality="Информационные системы", Phone="+7 900 000-30-03", Math1=4, Programming=5, Databases=4, English=2 }
        };
        public static List<Teacher> Teachers = new List<Teacher>
        {
            new Teacher { FullName="Романова Вера Николаевна", Department="Информатика", Position="Доцент", Phone="+7 900 000-40-01" },
            new Teacher { FullName="Жуков Пётр Львович", Department="Математика", Position="Преподаватель", Phone="+7 900 000-40-02" }
        };
        public static List<string> Groups => Students.Select(s => s.Group).Distinct().ToList();
    }
}
