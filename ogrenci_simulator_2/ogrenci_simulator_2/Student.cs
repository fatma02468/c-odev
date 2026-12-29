
namespace ogrenci_simulator_2
{
    public class Student
    {
        public string Name { get; set; } = "";
        public string University { get; set; } = "";
        public string Department { get; set; } = "";
        public string Grade { get; set; } = "";

        public int Energy { get; set; }
        public int Happiness { get; set; }
        public int Stress { get; set; }
        public decimal Money { get; set; }
        public int Health { get; set; }

        // JSON kayıt sistemi için
        public Student()
        {
            Energy = 100;
            Happiness = 100;
            Stress = 0;
            Money = 1000;
            Health = 100;
        }

        public Student(string name, string university,
            string department, string grade)
        {
            Name = name;
            University = university;
            Department = department;
            Grade = grade;

            Energy = 100;
            Happiness = 100;
            Stress = 0;
            Money = 1000;
            Health = 100;
        }
    }
}
