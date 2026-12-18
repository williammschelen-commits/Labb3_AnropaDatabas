using Microsoft.Data.SqlClient;
using MyMenuSystem;
using System.Data;

namespace Labb3_AnropaDatabas.Services
{
    internal static class SqlService
    {
        private const string connectionString = "Data Source = (localdb)\\MSSQLLocalDB;Database=SchoolDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;";

        private static List<string> GetStudentCountInEachClass()
        {
            var results = new List<string>();

            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            string query = @"
                SELECT
                Classes.ClassId,
                Classes.ClassName,
                Employee.FirstName AS MentorFirstName,
                Employee.LastName AS MentorLastName,
                COUNT(Student.StudentId) AS StudentCount
                FROM Classes
                INNER JOIN Student ON Classes.ClassId = Student.ClassId
                INNER JOIN Employee ON Classes.MentorId = Employee.EmployeeId
                GROUP BY Classes.ClassId, Classes.ClassName, Employee.FirstName, Employee.LastName;
            ";

            SqlCommand command = new SqlCommand(query, connection);

            SqlDataReader reader = command.ExecuteReader();

            int idCol = reader.GetOrdinal("ClassId");
            int nameCol = reader.GetOrdinal("ClassName");
            int countCol = reader.GetOrdinal("StudentCount");
            int mentorFirstNameCol = reader.GetOrdinal("MentorFirstName");
            int mentorLastNameCol = reader.GetOrdinal("MentorLastName");

            while (reader.Read())
            {
                int classId = reader.GetInt32(idCol);
                string className = reader.GetString(nameCol);
                int studentCount = reader.GetInt32(countCol);
                string mentorFirstName = reader.GetString(mentorFirstNameCol);
                string mentorLastName = reader.GetString(mentorLastNameCol);

                string form = studentCount == 1 ? "student" : "studenter";

                results.Add($"{classId}. {className} | Klassansvarig: {mentorFirstName} {mentorLastName} | {studentCount} {form}");
            }

            return results;
        }

        public static bool VerifyPersonalNumberWithSqlQuery(string input)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            string query = @"
                SELECT CASE
                    WHEN @PersonalNumber LIKE
                        '[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'
                    THEN 1
                    ELSE 0
                END;
            ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonalNumber", input);

            int result = Convert.ToInt32(command.ExecuteScalar());

            return result == 1;
        }

        private static List<string> GetCourseOverviewStringList()
        {
            var results = new List<string>();

            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            string query = @"
                SELECT
                    c.CourseId,
                    c.CourseName,
                    
                    AVG(
                    CASE g.Grade
                    	WHEN 'A' THEN 20
                    	WHEN 'B' THEN 17.5
                    	WHEN 'C' THEN 15
                    	WHEN 'D' THEN 12.5
                    	WHEN 'E' THEN 10
                    	WHEN 'F' THEN 0
                    END
                    ) AS AverageGrade,
                    
                    MAX(
                    CASE g.Grade
                    	WHEN 'A' THEN 20
                    	WHEN 'B' THEN 17.5
                    	WHEN 'C' THEN 15
                    	WHEN 'D' THEN 12.5
                    	WHEN 'E' THEN 10
                    	WHEN 'F' THEN 0
                    END
                    ) AS HighestGrade,
                    
                    MIN(
                    CASE g.Grade
                    	WHEN 'A' THEN 20
                    	WHEN 'B' THEN 17.5
                    	WHEN 'C' THEN 15
                    	WHEN 'D' THEN 12.5
                    	WHEN 'E' THEN 10
                    	WHEN 'F' THEN 0
                    END
                    ) AS LowestGrade
                    
                FROM Courses AS c
                LEFT JOIN StudentCourses AS sc ON c.CourseId = sc.CourseId
                LEFT JOIN Grades AS g ON g.StudentCourseId = sc.StudentCourseId
                GROUP BY c.CourseId, c.CourseName;";

            SqlCommand command = new SqlCommand(query, connection);

            SqlDataReader reader = command.ExecuteReader();

            int courseIdCol = reader.GetOrdinal("CourseId");
            int courseNameCol = reader.GetOrdinal("CourseName");
            int averageGradeCol = reader.GetOrdinal("AverageGrade");
            int highestGradeCol = reader.GetOrdinal("HighestGrade");
            int lowestGradeCol = reader.GetOrdinal("LowestGrade");

            while (reader.Read())
            {
                int courseId = reader.GetInt32(courseIdCol);
                string courseName = reader.GetString(courseNameCol);
                decimal? averageGrade = reader.IsDBNull(averageGradeCol) ? null : reader.GetDecimal(averageGradeCol);
                decimal? highestGrade = reader.IsDBNull(highestGradeCol) ? null : reader.GetDecimal(highestGradeCol);
                decimal? lowestGrade = reader.IsDBNull(lowestGradeCol) ? null : reader.GetDecimal(lowestGradeCol);

                string averageGradeText = averageGrade.HasValue ? $"{averageGrade.Value:F2}/20.0" : "N/A";
                string highestGradeText = ConvertGradeToLetter(highestGrade);
                string lowestGradeText = ConvertGradeToLetter(lowestGrade);

                results.Add($"{courseId}. {courseName} | Genomsnittligt betyg: {averageGradeText} | Högsta betyg: {highestGradeText} | Lägsta betyg: {lowestGradeText}");
            }

            return results;
        }

        private static string ConvertGradeToLetter(decimal? grade)
        {
            if (grade == null)
                return "N/A";

            return grade switch
            {
                20m => "A",
                17.5m => "B",
                15m => "C",
                12.5m => "D",
                10m => "E",
                0m => "F",
                _ => "N/A"
            };
        }
        public static MenuResult DisplayClassInfo()
        {
            List<string> list = GetStudentCountInEachClass();
            Message.DisplayListOfStrings(list);

            UserInput.WaitForUserConfirm();

            return MenuResult.Continue;
        }
        public static MenuResult DisplayCourseOverview()
        {
            List<string> strings = GetCourseOverviewStringList();
            Message.DisplayListOfStrings(strings);
            UserInput.WaitForUserConfirm();

            return MenuResult.Continue;
        }
    }
}
