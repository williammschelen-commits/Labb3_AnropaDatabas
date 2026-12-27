using Labb3_AnropaDatabas.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyMenuSystem;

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

            Menu userPickSortingMenu = new Menu(new List<MenuOption>
            {
                new MenuOption("Förnamn (Stigande)", () => { studentSort = StudentSort.FirstName; sortDirection = SortDirection.Ascending; return MenuResult.Exit; }),
                new MenuOption("Förnamn (Fallande)", () => { studentSort = StudentSort.FirstName; sortDirection = SortDirection.Descending; return MenuResult.Exit; }),
                new MenuOption("Efternamn (Stigande)", () => { studentSort = StudentSort.LastName; sortDirection = SortDirection.Ascending; return MenuResult.Exit; }),
                new MenuOption("Efternamn (Fallande)", () => { studentSort = StudentSort.LastName; sortDirection = SortDirection.Descending; return MenuResult.Exit; })
            }, "Vad vill du sortera på?", "Ingen sortering.");
            userPickSortingMenu.Display();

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
            List<Student> students = DatabaseInteractionService.GetListOfType<Student>(
                q => q.Include(s => s.Class)
                .Include(s => s.StudentCourses)
                    .ThenInclude(sc => sc.Course)
                .Include(s => s.StudentCourses)
                    .ThenInclude(sc => sc.Grades)
                );

            return letUserSort ? UserSortStudents(students).ToList() : students.ToList();
        }

        private static void DisplayStudentList(List<Student> students)
        {
            if (students.Count < 1)
            {
                return;
            }

            var menuOptions = new List<MenuOption>();
            foreach (var student in students)
            {
                string optionTitle = $"{student.FirstName} {student.LastName} | {student.Class.ClassName}";
                var option = new MenuOption(optionTitle, () =>
                {
                    DisplayStudentOverview(student);
                    return MenuResult.Continue;
                });

                menuOptions.Add(option);
            }
            var menu = new Menu(menuOptions, "Studenter").Display();
        }

        private static MenuResult DisplayStudentOverview(Student student)
        {
            List<MenuOption> studentCoursesOption = new List<MenuOption>();
            foreach (var studentCourse in student.StudentCourses)
            {
                Grade? courseGrade = studentCourse.Grades.FirstOrDefault();

                string currentGrade = courseGrade != null ? $"{courseGrade.Grade1.ToString()}" : "N/A";
                var activeString = studentCourse.Course.IsActive ? "Pågående" : "Avslutad";

                studentCoursesOption.Add(new MenuOption($"{studentCourse.Course.CourseName} | {activeString} | Betyg: {currentGrade}",
                    () =>
                    {
                        Menu menu = new Menu(new List<MenuOption>
                        {
                            new MenuOption("Sätt betyg", () =>
                            {
                                bool gradeChanged = GradeService.SetGrade(studentCourse);
                                if (gradeChanged)
                                {
                                    return MenuResult.Exit;
                                }
                                return MenuResult.Continue;
                            })
                        }, $"{studentCourse.Course.CourseName} | {activeString} | Betyg: {currentGrade}");
                        MenuResult menuResult = menu.Display();

                        return menuResult;
                    }));
            }
            Menu studentCourseMenu = new Menu(studentCoursesOption, "Studentens kurser");
            studentCourseMenu.Display();

            return MenuResult.Continue;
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
            List<Class> classes = DatabaseInteractionService.GetListOfType<Class>(
                q => q
                .Include(c => c.Students)
                    .ThenInclude(s => s.StudentCourses)
                        .ThenInclude(sc => sc.Course)
                .Include(c => c.Students)
                    .ThenInclude(s => s.StudentCourses)
                        .ThenInclude(sc => sc.Grades)
                ).ToList();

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

        public static MenuResult DisplayStudentCourseOverview()
        {
            using SqlConnection connection = SqlService.GetSqlConnection();
            connection.Open();

            string getCoursesQuery = @"
                SELECT
                    c.CourseId,
                    c.CourseName
                FROM Courses AS c;
            ";

            SqlCommand getCoursesCommand = new SqlCommand(getCoursesQuery, connection);

            SqlDataReader coursesReader = getCoursesCommand.ExecuteReader();

            var courses = new Dictionary<string, string>();

            while (coursesReader.Read())
            {
                string? key = coursesReader["CourseId"].ToString();

                string? value = coursesReader["CourseName"].ToString();

                if (key != null && value != null)
                    courses.Add(key, value);
            }

            coursesReader.Close();

            if (courses.Count <= 0)
            {
                Message.WriteLine(new Message("Det finns inga kurser.", MessageType.ERROR));
                UserInput.WaitForUserConfirm();
                return MenuResult.Continue;
            }

            var numberPairs = new Dictionary<string, string>();

            // one based index
            int index = 1;

            var list = new List<string>();

            foreach (var pair in courses)
            {
                string actual = pair.Key;

                string visual = index.ToString();

                numberPairs.Add(actual, visual);
                index++;

                list.Add($"{visual}. {pair.Value}");
            }

            Message.DisplayListOfStrings(list);

            string userChoice;
            while (true)
            {
                int input = UserInput.GetInt();

                if (input >= 1 && input < index)
                {
                    userChoice = input.ToString();
                    break;
                }
                Message.WriteLine(new Message("Felaktigt inmatning, försök igen.", MessageType.ERROR));
            }

            var chosenCourseId = numberPairs.First(p => p.Value == userChoice).Key;


            string query = @"
                SELECT
                    s.FirstName,
                    s.LastName,
                    cl.ClassName,
                    co.CourseName
                FROM StudentCourses AS sc
                    INNER JOIN Student AS s
                        ON sc.StudentId = s.StudentId
                    INNER JOIN Classes AS cl
                        ON cl.ClassId = s.ClassId
                    INNER JOIN Courses AS co
                        ON co.CourseId = sc.CourseId
                    LEFT JOIN Grades AS g
                        ON g.StudentCourseId = sc.StudentCourseId
                WHERE co.CourseId = @CourseId
                    AND sc.IsOngoing = 1
                    AND g.Grade IS NULL;
            ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CourseId", chosenCourseId);

            SqlDataReader reader = command.ExecuteReader();

            int firstNameCol = reader.GetOrdinal("FirstName");
            int lastNameCol = reader.GetOrdinal("LastName");
            int classNameCol = reader.GetOrdinal("ClassName");
            int courseNameCol = reader.GetOrdinal("CourseName");

            var strings = new List<string>();

            while (reader.Read())
            {
                string firstName = reader.GetString(firstNameCol);
                string lastName = reader.GetString(lastNameCol);
                string className = reader.GetString(classNameCol);
                string courseName = reader.GetString(courseNameCol);

                strings.Add($"{firstName} {lastName} | {className} | {courseName}");
            }

            Message.DisplayListOfStrings(strings);

            UserInput.WaitForUserConfirm();
            return MenuResult.Continue;
        }
    }
}
