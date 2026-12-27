using Microsoft.Data.SqlClient;
using MyMenuSystem;

namespace Labb3_AnropaDatabas.Services
{
    internal static class SqlService
    {
        private const string connectionString = "Data Source = (localdb)\\MSSQLLocalDB;Database=SchoolDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;";

        public static SqlConnection GetSqlConnection() => new SqlConnection(connectionString);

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

        public static MenuResult DisplayClassInfo()
        {
            List<string> list = GetStudentCountInEachClass();
            Message.DisplayListOfStrings(list);

            UserInput.WaitForUserConfirm();

            return MenuResult.Continue;
        }
    }
}
