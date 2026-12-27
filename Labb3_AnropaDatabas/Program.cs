using Labb3_AnropaDatabas.Services;
using Microsoft.EntityFrameworkCore;
using MyMenuSystem;
using System.Text;

namespace Labb3_AnropaDatabas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var startMenu = new Menu(new List<MenuOption>
            {
                new MenuOption("Studenthantering", () =>
                {
                    Menu studentMenu = new Menu(new List<MenuOption>
                    {
                        new MenuOption("Hämta alla studenter", StudentService.UserGetStudents),
                        new MenuOption("Hämta alla studenter i en viss klass", StudentService.UserGetClasses),
                        new MenuOption("Lägg till ny student", StudentService.UserAddNewStudent),
                        new MenuOption("Student kursöversikt (Pågående och icke betygsatta)", StudentService.DisplayStudentCourseOverview)
                    }, "Studenthantering");
                    studentMenu.Display();
                    return MenuResult.Continue;
                }),
                new MenuOption("Personalhantering", () =>
                {
                    Menu employeeMenu = new Menu(new List<MenuOption>
                    {
                        new MenuOption("Hämta personal", EmployeeService.UserGetEmployees),
                        new MenuOption("Lägg till ny personal", EmployeeService.UserAddNewEmployee),
                        new MenuOption("Personalöversikt", EmployeeService.DisplayEmployeeOverview),
                        new MenuOption("Avdelningsöversikt", EmployeeService.DisplayDepartmentOverview),
                        new MenuOption("Avdelnings kostnader", EmployeeService.DisplayDepartmentCosts),
                        new MenuOption("Lärares betygsättning", EmployeeService.DisplayTeacherGradings)
                    }, "Personalhantering");
                    employeeMenu.Display();
                    return MenuResult.Continue;
                }),
                new MenuOption("Klasser och kurser", () =>
                {
                    Menu studyMenu = new Menu(new List<MenuOption>
                    {
                        new MenuOption("Klassinfo", SqlService.DisplayClassInfo),
                        new MenuOption("Kursöversikt", CourseService.DisplayCourseOverview),
                        new MenuOption("Visa aktiva kurser", CourseService.DisplayActiveCourses)                   
                    }, "Klasser och kurser");
                    studyMenu.Display();
                    return MenuResult.Continue;
                })
            }, "Labb 4 - SchoolDB", "Avsluta").Display();
        }
    }
}
