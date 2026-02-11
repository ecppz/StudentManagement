using System.Xml.Linq;

namespace StudentManagement.Classes
{
    public class DistanceStudent : Student
    {
        public override string ShowInfo()
        {
            return $"[Distance] {Name} ({StudentId}) - Promedio: {(Grades.Count > 0 ? Grades.Average() : 0):F2}";
        }
    }
}
