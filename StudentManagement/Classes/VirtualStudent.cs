namespace StudentManagement.Classes
{
    public class VirtualStudent : Student
    {
        public override string ShowInfo() 
        { 
            return $"[Virtual] {Name} ({StudentId}) - Promedio: {(Grades.Count > 0 ? Grades.Average() : 0):F2}"; 
        }
    }
}
