using StudentManagement.Classes;
using StudentManagement.Services;

namespace StudentManagement
{
   internal class Program
    {
        static void Main(string[] args)
        {
            var studentService = new StudentService();
            var group = new Group { Name = "Grupo A", Students = new List<Student>() };

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("===== menú principal =====");
                Console.WriteLine("1. agregar estudiante");
                Console.WriteLine("2. registrar calificación");
                Console.WriteLine("3. listar calificaciones");
                Console.WriteLine("4. calcular porcentaje de aprobados");
                Console.WriteLine("5. Salir");
                Console.Write("seleccione una opción: ");
                string option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        Console.Write("Ingrese ID del estudiante: ");
                        string id = Console.ReadLine();
                        Console.Write("Ingrese nombre del estudiante: ");
                        string name = Console.ReadLine();
                        var student = new DistanceStudent { StudentId = id, Name = name };
                        var resultAdd = studentService.AddStudent(group, student);
                        Console.WriteLine(resultAdd.Message);
                        break;

                    case "2":
                        Console.Write("Ingrese ID del estudiante: ");
                        string idGrade = Console.ReadLine();
                        var studentFound = group.Students.FirstOrDefault(s => s.StudentId == idGrade);

                        if (studentFound != null)
                        {
                            Console.Write("Ingrese nota: ");
                            if (double.TryParse(Console.ReadLine(), out double grade))
                            {
                                var resultGrade = studentService.RegisterGrade(studentFound, grade);
                                Console.WriteLine(resultGrade.Message);
                            }
                            else
                            {
                                Console.WriteLine("Nota inválida.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Estudiante no encontrado.");
                        }
                        break;

                    case "3":
                        var resultList = studentService.ListGrades(group);
                        Console.WriteLine(resultList.Message);
                        foreach (var info in resultList.Data)
                        {
                            Console.WriteLine(info);
                        }
                        break;

                    case "4":
                        var resultPercent = studentService.CalculateApprovalPercentage(group);
                        Console.WriteLine(resultPercent.Message);
                        break;

                    case "5":
                        exit = true;
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }
        }
    }
}
