using Labb3_AnropaDatabas.Data;
using Labb3_AnropaDatabas.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using MyMenuSystem;
using System.Collections;
using System.Linq.Expressions;
using System.Text;

namespace Labb3_AnropaDatabas.Services
{
    internal static class StudentService
    {
        private enum StudentSort
        {
            FirstName,
            LastName
        }
        private enum SortDirection
        {
            Ascending,
            Descending
        }
        private static IEnumerable<Student> UserSortStudents(IEnumerable<Student> students)
        {
            if (students.Count() == 0)
            {
                return students;
            }

            StudentSort? studentSort = null;
            SortDirection? sortDirection = null;

            var userPickSortingMenu = new Menu(new List<MenuOption>
            {
                new MenuOption("Förnamn (Stigande)", () => { studentSort = StudentSort.FirstName; sortDirection = SortDirection.Ascending; return MenuResult.Exit; }),
                new MenuOption("Förnamn (Fallande)", () => { studentSort = StudentSort.FirstName; sortDirection = SortDirection.Descending; return MenuResult.Exit; }),
                new MenuOption("Efternamn (Stigande)", () => { studentSort = StudentSort.LastName; sortDirection = SortDirection.Ascending; return MenuResult.Exit; }),
                new MenuOption("Efternamn (Fallande)", () => { studentSort = StudentSort.LastName; sortDirection = SortDirection.Descending; return MenuResult.Exit; })
            }, "Vad vill du sortera på?", "Inget.").Display();

            switch (studentSort)
            {
                case StudentSort.FirstName:
                    students = sortDirection == SortDirection.Ascending ? students.OrderBy(s => s.FirstName) : students.OrderByDescending(s => s.FirstName);
                    break;

                case StudentSort.LastName:
                    students = sortDirection == SortDirection.Ascending ? students.OrderBy(s => s.LastName) : students.OrderByDescending(s => s.LastName);
                    break;
            }

            return students;
        }
        private static List<Student> GetStudents(bool letUserSort = false)
        {
            List<Student> students = DatabaseInteractionService.GetListOfType<Student>(s => s.Class);

            return letUserSort ? UserSortStudents(students).ToList() : students.ToList();
        }

        private static void DisplayStudentList(List<Student> students)
        {
            List<string> strings = new List<string>();
            foreach (var s in students)
            {
                strings.Add($"{s.StudentId}. {s.FirstName} {s.LastName} | {s.Class.ClassName}");
            }
            Message.DisplayListOfStrings(strings);
        }

        public static MenuResult UserGetStudents()
        {
            var students = GetStudents(true);

            if (students.Count == 0)
            {
                Message.WriteLine(new Message("Inga Studenter hittades.", MessageType.ERROR));
                UserInput.WaitForUserConfirm();
                return MenuResult.Continue;
            }

            DisplayStudentList(students);

            UserInput.WaitForUserConfirm();
            return MenuResult.Continue;
        }

        public static MenuResult UserGetClasses()
        {
            List<Class> classes = DatabaseInteractionService.GetListOfType<Class>(c => c.Students).ToList();

            if (classes.Count == 0)
            {
                Message.WriteLine(new Message("Inga klasser hittades.", MessageType.ERROR));
                UserInput.WaitForUserConfirm();
                return MenuResult.Continue;
            }

            Class? selectedClass = UserInput.UserGetObjectFromList<Class>(classes, c => c.ClassName);

            if (selectedClass == null)
            {
                Message.WriteLine(new Message("Ingen klass kunde väljas.", MessageType.ERROR));
                UserInput.WaitForUserConfirm();
                return MenuResult.Continue;
            }

            if (selectedClass.Students.Count == 0)
            {
                Message.WriteLine(new Message("Inga studenter hittades i klassen.", MessageType.ERROR));
                UserInput.WaitForUserConfirm();
                return MenuResult.Continue;
            }

            var students = UserSortStudents(selectedClass.Students).ToList();

            DisplayStudentList(students);

            UserInput.WaitForUserConfirm();

            return MenuResult.Continue;
        }

        public static MenuResult UserAddNewStudent()
        {
            List<Class> classes = DatabaseInteractionService.GetListOfType<Class>().ToList();

            if (classes.Count == 0)
            {
                Message.WriteLine(new Message("Inga klasser hittades.", MessageType.ERROR));
                UserInput.WaitForUserConfirm();
                return MenuResult.Continue;
            }

            var newStudent = new Student();

            Message.WriteLine(new Message("Ange studentens förnamn:", MessageType.INPUT));
            newStudent.FirstName = NameFormatHelper.FormatName(UserInput.GetString());

            Message.WriteLine(new Message("Ange studentens efternamn:", MessageType.INPUT));
            newStudent.LastName = NameFormatHelper.FormatName(UserInput.GetString());

            newStudent.PersonalNumber = PersonalNumberService.GetValidPersonalNumber("studentens");

            newStudent.Email = EmailService.GetEmail("studentens");

            Class? selectedClass = UserInput.UserGetObjectFromList<Class>(classes, c => c.ClassName);

            if (selectedClass == null)
            {
                Message.WriteLine(new Message("Ingen klass hittades eller valdes inte.", MessageType.ERROR));
                return MenuResult.Continue;
            }

            newStudent.ClassId = selectedClass.ClassId;

            Message.WriteLine(new Message(
                "Vill du spara det här i databasen?\n" +
                $"{newStudent.FirstName} {newStudent.LastName} | {newStudent.PersonalNumber} | {newStudent.Email} | {selectedClass.ClassName}\n"
                , MessageType.INPUT));

            bool userConfirmation = UserInput.GetYesOrNo();

            if (userConfirmation)
            {
                DatabaseInteractionService.AddToDatabase(newStudent);
                Message.WriteLine(new Message("Dina ändringar har sparats."));
            }
            else
            {
                Message.WriteLine(new Message("Avbryter."));
            }

            UserInput.WaitForUserConfirm();

            return MenuResult.Continue;
        }
    }
}
