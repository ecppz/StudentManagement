using StudentManagement.Classes;
using StudentManagement.Responses;

namespace StudentManagement.Interfaces
{
    public interface IStudentService
    {
        OperationResult AddStudent(Group group, Student student);
        OperationResult RegisterGrade(Student student, double grade);
        OperationResult ListGrades(Group group); 
        OperationResult CalculateApprovalPercentage(Group group);
    }
}
