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
                    var studentMenu = new Menu(new List<MenuOption>
                    {
                        new MenuOption("Hämta alla studenter", StudentService.UserGetStudents),
                        new MenuOption("Hämta alla studenter i en viss klass", StudentService.UserGetClasses),
                        new MenuOption("Lägg till ny student", StudentService.UserAddNewStudent)
                    }, "Studenthantering").Display();
                    return MenuResult.Continue;
                }),
                new MenuOption("Personalhantering", () =>
                {
                    var studentMenu = new Menu(new List<MenuOption>
                    {
                        new MenuOption("Hämta personal", EmployeeService.UserGetEmployees),
                        new MenuOption("Lägg till ny personal", EmployeeService.UserAddNewEmployee)
                    }, "Personalhantering").Display();
                    return MenuResult.Continue;
                }),
                new MenuOption("Klasser och kurser", () =>
                {
                    var studentMenu = new Menu(new List<MenuOption>
                    {
                        new MenuOption("Klassinfo", SqlService.DisplayClassInfo),
                        new MenuOption("Kursöversikt", SqlService.DisplayCourseOverview)
                    }, "Klasser och kurser").Display();
                    return MenuResult.Continue;
                })
            }, "Labb 3 - SchoolDB", "Avsluta").Display();
        }
    }
}
