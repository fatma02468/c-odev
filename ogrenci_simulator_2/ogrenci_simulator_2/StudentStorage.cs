
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ogrenci_simulator_2
{
    public static class StudentStorage
    {
        private static readonly string filePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "students.json");

        public static List<Student> LoadStudents()
        {
            if (!File.Exists(filePath))
                return new List<Student>();

            try
            {
                string json = File.ReadAllText(filePath);

                return JsonSerializer.Deserialize<List<Student>>(json)
                       ?? new List<Student>();
            }
            catch
            {
                return new List<Student>();
            }
        }

        public static void SaveStudents(List<Student> students)
        {
            string json = JsonSerializer.Serialize(
                students,
                new JsonSerializerOptions { WriteIndented = true }
            );

            File.WriteAllText(filePath, json);
        }

        public static void AddStudent(Student student)
        {
            List<Student> students = LoadStudents();
            students.Add(student);
            SaveStudents(students);
        }

        public static void UpdateStudent(Student updatedStudent)
        {
            List<Student> students = LoadStudents();

            int index = students.FindIndex(s =>
                s.Name == updatedStudent.Name &&
                s.University == updatedStudent.University &&
                s.Department == updatedStudent.Department &&
                s.Grade == updatedStudent.Grade);

            if (index >= 0)
            {
                students[index] = updatedStudent;
                SaveStudents(students);
            }
        }

        public static void DeleteStudent(Student student)
        {
            List<Student> students = LoadStudents();

            students.RemoveAll(s =>
                s.Name == student.Name &&
                s.University == student.University &&
                s.Department == student.Department &&
                s.Grade == student.Grade);

            SaveStudents(students);
        }
    }
}
