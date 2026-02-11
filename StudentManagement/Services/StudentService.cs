using StudentManagement.Classes;
using StudentManagement.Interfaces;
using StudentManagement.Responses;

namespace StudentManagement.Services
{
    public class StudentService : IStudentService
    {
        public OperationResult AddStudent(Group group, Student student)
        {
            group.Students.Add(student);
            return new OperationResult { Success = true, Data = student, Message = "Estudiante agregado correctamente" };
        }

        public OperationResult RegisterGrade(Student student, double grade)
        {
            student.Grades.Add(grade);
            return new OperationResult { Success = true, Data = student, Message = "Calificación registrada" };
        }

        public OperationResult ListGrades(Group group)
        {
            var data = group.Students.Select(s => $"{s.Name} - Promedio: {(s.Grades.Count > 0 ? s.Grades.Average() : 0):F2}").ToList();
            return new OperationResult { Success = true, Data = data, Message = "Listado de calificaciones generado" };
        }

        public OperationResult CalculateApprovalPercentage(Group group)
        {
            if (group.Students.Count == 0)
                return new OperationResult { Success = false, Message = "No hay estudiantes en el grupo" };

            int approved = group.Students.Count(s => (s.Grades.Count > 0 ? s.Grades.Average() : 0) >= 70);
            double percentage = (double)approved / group.Students.Count * 100;

            return new OperationResult { Success = true, Data = percentage, Message = $"Porcentaje de aprobados: {percentage:F2}%" };
        }
    }
}
