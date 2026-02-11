namespace StudentManagement.Classes
{
    public abstract class Student
    {
        public string StudentId { get; set; }
        public string Name { get; set; }
        public List<double> Grades { get; set; } = new List<double>();
        public abstract string ShowInfo();
    }
}
