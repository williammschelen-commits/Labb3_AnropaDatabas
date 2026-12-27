using Labb3_AnropaDatabas.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using MyMenuSystem;
using System;
using System.Collections.Generic;
using System.Text;

namespace Labb3_AnropaDatabas.Services
{
    internal static class CourseService
    {
        private static List<string> GetCourseOverviewStringList()
        {
            var results = new List<string>();

            using SqlConnection connection = SqlService.GetSqlConnection();
            connection.Open();

            string query = @"
                SELECT
                    c.CourseId,
                    c.CourseName,
                    c.IsActive,
                    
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
                GROUP BY c.CourseId, c.CourseName, c.IsActive;";

            SqlCommand command = new SqlCommand(query, connection);

            SqlDataReader reader = command.ExecuteReader();

            int courseIdCol = reader.GetOrdinal("CourseId");
            int courseNameCol = reader.GetOrdinal("CourseName");
            int isActiveCol = reader.GetOrdinal("IsActive");
            int averageGradeCol = reader.GetOrdinal("AverageGrade");
            int highestGradeCol = reader.GetOrdinal("HighestGrade");
            int lowestGradeCol = reader.GetOrdinal("LowestGrade");

            while (reader.Read())
            {
                int courseId = reader.GetInt32(courseIdCol);
                string courseName = reader.GetString(courseNameCol);
                bool isActive = reader.GetBoolean(isActiveCol);
                string isActiveString = isActive ? "Aktiv" : "Inaktiv";
                decimal? averageGrade = reader.IsDBNull(averageGradeCol) ? null : reader.GetDecimal(averageGradeCol);
                decimal? highestGrade = reader.IsDBNull(highestGradeCol) ? null : reader.GetDecimal(highestGradeCol);
                decimal? lowestGrade = reader.IsDBNull(lowestGradeCol) ? null : reader.GetDecimal(lowestGradeCol);

                string averageGradeText = averageGrade.HasValue ? $"{averageGrade.Value:F2}/20.0" : "N/A";
                string highestGradeText = ConvertGradeToLetter(highestGrade);
                string lowestGradeText = ConvertGradeToLetter(lowestGrade);

                results.Add($"{courseId}. {courseName} ({isActiveString}) | Genomsnittligt betyg: {averageGradeText} | Högsta betyg: {highestGradeText} | Lägsta betyg: {lowestGradeText}");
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

        public static MenuResult DisplayCourseOverview()
        {
            List<string> strings = GetCourseOverviewStringList();
            Message.DisplayListOfStrings(strings);
            UserInput.WaitForUserConfirm();

            return MenuResult.Continue;
        }

        public static MenuResult DisplayActiveCourses()
        {
            var courses = DatabaseInteractionService.GetListOfType<Course>(q => q.Where(c => c.IsActive));

            if (courses.Count < 1)
            {
                Message.WriteLine(new Message("Det finns inga aktiva kurser."));
                
                return MenuResult.Continue;
            }

            var strings = new List<string>();
            
            foreach (var course in courses)
            {
                strings.Add($"{course.CourseId}. {course.CourseName}");
            }

            Message.WriteLine(new Message("Aktiva kurser"));
            Message.DisplayListOfStrings(strings);

            UserInput.WaitForUserConfirm();
            return MenuResult.Continue;
        }
    }
}
