using Labb3_AnropaDatabas.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyMenuSystem;
using System.Data;

namespace Labb3_AnropaDatabas.Services
{
    internal class EmployeeService
    {
        public static MenuResult UserGetEmployees()
        {
            var employees = DatabaseInteractionService.GetListOfType<Employee>(q => q.Include(e => e.JobTitle).Include(e => e.Department));

            if (employees.Count == 0)
            {
                Message.WriteLine(new Message("Ingen personal hittades.", MessageType.ERROR));
                UserInput.WaitForUserConfirm();
                return MenuResult.Continue;
            }

            var currentEmployeeTitles = new List<(int Id, string Title)>();
            int? selectedTitleId = null;

            List<string> listToDisplay = new List<string>();

            Message.WriteLine(new Message("Vill du sortera på en kategori?", MessageType.INPUT));
            bool userWantsToSort = UserInput.GetYesOrNo();
            if (userWantsToSort)
            {
                foreach (Employee employee in employees)
                {
                    if (currentEmployeeTitles.Any(t => t.Id == employee.JobTitleId))
                    {
                        continue;
                    }

                    currentEmployeeTitles.Add((employee.JobTitleId, employee.JobTitle.JobTitleName));
                }
                selectedTitleId = UserInput.UserGetObjectFromList<(int, string)>(currentEmployeeTitles, t => t.Item2).Item1;
            }

            foreach (var employee in employees)
            {
                if (selectedTitleId != null && employee.JobTitleId != selectedTitleId)
                    continue;

                listToDisplay.Add($"{employee.EmployeeId}. {employee.FirstName} {employee.LastName} | {employee.Email} | {employee.PersonalNumber} | {employee.Department.DepartmentName}, {employee.JobTitle.JobTitleName} | Månadslön: {employee.MonthlySalary}");
            }

            Message.DisplayListOfStrings(listToDisplay);

            UserInput.WaitForUserConfirm();
            return MenuResult.Continue;
        }

        public static MenuResult UserAddNewEmployee()
        {
            List<JobTitle> jobTitles = DatabaseInteractionService.GetListOfType<JobTitle>();

            List<Department> departments = DatabaseInteractionService.GetListOfType<Department>();

            if (jobTitles.Count == 0)
            {
                Message.WriteLine(new Message("Inga jobbtitlar hittades.", MessageType.ERROR));
                UserInput.WaitForUserConfirm();
                return MenuResult.Continue;
            }

            if (departments.Count == 0)
            {
                Message.WriteLine(new Message("Inga avdelningar hittades.", MessageType.ERROR));
                UserInput.WaitForUserConfirm();
                return MenuResult.Continue;
            }

            var newEmployee = new Employee();

            Message.WriteLine(new Message("Ange personalens förnamn:", MessageType.INPUT));
            newEmployee.FirstName = NameFormatHelper.FormatName(UserInput.GetString());

            Message.WriteLine(new Message("Ange personalens efternamn:", MessageType.INPUT));
            newEmployee.LastName = NameFormatHelper.FormatName(UserInput.GetString());

            newEmployee.PersonalNumber = PersonalNumberService.GetValidPersonalNumber("personalens");

            newEmployee.Email = EmailService.GetEmail("personalens");

            JobTitle? selectedJobTitle = UserInput.UserGetObjectFromList<JobTitle>(jobTitles, t => t.JobTitleName);

            if (selectedJobTitle == null)
            {
                Message.WriteLine(new Message("Ingen titel hittades eller valdes inte.", MessageType.ERROR));
                return MenuResult.Continue;
            }

            newEmployee.JobTitleId = selectedJobTitle.JobTitleId;

            Department? selectedDepartment = UserInput.UserGetObjectFromList<Department>(departments, d => d.DepartmentName);

            if (selectedDepartment == null)
            {
                Message.WriteLine(new Message("Ingen avdelning hittades eller valdes inte.", MessageType.ERROR));
                return MenuResult.Continue;
            }

            newEmployee.DepartmentId = selectedDepartment.DepartmentId;

            do
            {
                Message.WriteLine(new Message("Ange personalens ursprungliga månadslön:", MessageType.INPUT));
                newEmployee.MonthlySalary = UserInput.GetDecimal();

                if (newEmployee.MonthlySalary <= 0m)
                    Message.WriteLine(new Message("Du behöver ange ett värde över 0.", MessageType.ERROR));

            } while (newEmployee.MonthlySalary <= 0m);

            Message.WriteLine(new Message(
                "Vill du spara det här i databasen?\n" +
                $"{newEmployee.FirstName} {newEmployee.LastName} | {newEmployee.PersonalNumber} | {newEmployee.Email} | {selectedDepartment.DepartmentName}, {selectedJobTitle.JobTitleName} | Månadslön: {newEmployee.MonthlySalary}\n"
                , MessageType.INPUT));

            bool userConfirmation = UserInput.GetYesOrNo();

            if (userConfirmation)
            {
                newEmployee.HireDate = DateOnly.FromDateTime(DateTime.Now);

                DatabaseInteractionService.AddToDatabase(newEmployee);
                Message.WriteLine(new Message("Dina ändringar har sparats."));
            }
            else
            {
                Message.WriteLine(new Message("Avbryter."));
            }

            UserInput.WaitForUserConfirm();

            return MenuResult.Continue;
        }

        public static MenuResult DisplayDepartmentOverview()
        {
            List<Department> departments = DatabaseInteractionService.GetListOfType<Department>(q => q.Include(t => t.Employees).ThenInclude(e => e.JobTitle));

            if (departments.Count < 1)
            {
                Message.WriteLine(new Message("Hittade inga avdelningar.", MessageType.ERROR));
                UserInput.WaitForUserConfirm();
                return MenuResult.Continue;
            }

            var strings = new List<string>();

            foreach (var department in departments)
            {
                var departmentEmployees = department.Employees;

                var teachers = departmentEmployees.Where(e => e.JobTitle.JobTitleName == "Teacher");
                int teacherCount = teachers.Count();

                var other = departmentEmployees.Where(e => teachers.Contains(e));

                string toAdd;

                if (teacherCount >= 1)
                {
                    toAdd = teacherCount == departmentEmployees.Count ? $"{teacherCount} lärare" : $"{department.Employees.Count} ({teacherCount} lärare)";
                }
                else
                {
                    toAdd = $"{department.Employees.Count}";
                }

                strings.Add($"{department.DepartmentName} | {toAdd} jobbar på avdelningen");
            }

            Message.DisplayListOfStrings(strings);

            UserInput.WaitForUserConfirm();
            return MenuResult.Continue;
        }

        public static MenuResult DisplayEmployeeOverview()
        {
            using SqlConnection connection = SqlService.GetSqlConnection();
            connection.Open();

            string query = @"
                SELECT
                e.FirstName,
                e.LastName,
                d.DepartmentName,
                jt.JobTitleName,
                DATEDIFF(YEAR, e.HireDate, GETDATE()) -
                	CASE
                		WHEN MONTH(e.HireDate) > MONTH(GETDATE()) 
                              OR (MONTH(e.HireDate) = MONTH(GETDATE()) AND DAY(e.HireDate) > DAY(GETDATE())) 
                            THEN 1 ELSE 0 
                        END AS ServiceYears
                FROM Employee AS e
                INNER JOIN JobTitle AS jt
                ON jt.JobTitleId = e.JobTitleId
                INNER JOIN Departments AS d
                ON d.DepartmentId = e.DepartmentId;
            ";

            SqlCommand command = new SqlCommand(query, connection);

            SqlDataReader reader = command.ExecuteReader();

            int firstNameCol = reader.GetOrdinal("FirstName");
            int lastNameCol = reader.GetOrdinal("LastName");
            int departmentNameCol = reader.GetOrdinal("DepartmentName");
            int jobTitleNameCol = reader.GetOrdinal("JobTitleName");
            int serviceYearsCol = reader.GetOrdinal("ServiceYears");

            var strings = new List<string>();

            while (reader.Read())
            {
                string firstName = reader.GetString(firstNameCol);
                string lastName = reader.GetString(lastNameCol);
                string departmentName = reader.GetString(departmentNameCol);
                string jobTitleName = reader.GetString(jobTitleNameCol);
                int serviceYears = reader.GetInt32(serviceYearsCol);

                strings.Add($"{firstName} {lastName} | {departmentName}, {jobTitleName} | {serviceYears} år");
            }

            Message.DisplayListOfStrings(strings);

            UserInput.WaitForUserConfirm();
            return MenuResult.Continue;
        }

        public static MenuResult DisplayDepartmentCosts()
        {
            using SqlConnection connection = SqlService.GetSqlConnection();
            connection.Open();

            string query = @"
                SELECT
                    d.DepartmentName,
                    SUM(e.MonthlySalary) AS TotalMonthlySalaryCost,
                    AVG(e.MonthlySalary) AS AverageMonthlySalary,
                    COUNT(e.EmployeeId) AS NumberOfEmployees
                FROM Departments AS d
                INNER JOIN Employee AS e
                    ON d.DepartmentId = e.DepartmentId
                GROUP BY
                    d.DepartmentId,
                    d.DepartmentName
                ORDER BY
                    d.DepartmentName;
            ";

            SqlCommand command = new SqlCommand(query, connection);

            SqlDataReader reader = command.ExecuteReader();

            int departmentNameCol = reader.GetOrdinal("DepartmentName");
            int totalMonthlySalaryCostCol = reader.GetOrdinal("TotalMonthlySalaryCost");
            int averageMonthlySalaryCol = reader.GetOrdinal("AverageMonthlySalary");
            int numberOfEmployeesCol = reader.GetOrdinal("NumberOfEmployees");

            var strings = new List<string>();

            while (reader.Read())
            {
                string departmentName = reader.GetString(departmentNameCol);
                decimal totalMonthlySalaryCost = reader.GetDecimal(totalMonthlySalaryCostCol);
                decimal averageMonthlySalary = reader.GetDecimal(averageMonthlySalaryCol);
                int numberOfEmployees = reader.GetInt32(numberOfEmployeesCol);

                strings.Add($"{departmentName} | Totala måntatliga lönekostnad: {totalMonthlySalaryCost} | Medellön: {averageMonthlySalary} | {numberOfEmployees} anställda");
            }

            Message.DisplayListOfStrings(strings);

            UserInput.WaitForUserConfirm();
            return MenuResult.Continue;
        }

        public static MenuResult DisplayTeacherGradings()
        {
            using SqlConnection connection = SqlService.GetSqlConnection();
            connection.Open();

            string query = @"
                SELECT
                    e.FirstName,
                    e.LastName,
                    COUNT(g.GradeId) AS NumberOfGrades
                FROM Employee AS e
                INNER JOIN JobTitle AS jt ON e.JobTitleId = jt.JobTitleId
                LEFT JOIN Grades AS g ON e.EmployeeId = g.EmployeeId
                WHERE jt.JobTitleName = 'Teacher'
                GROUP BY
                    e.EmployeeId,
                    e.FirstName,
                    e.LastName
                ORDER BY
                    e.LastName;
            ";

            SqlCommand command = new SqlCommand(query, connection);

            SqlDataReader reader = command.ExecuteReader();

            int firstNameCol = reader.GetOrdinal("FirstName");
            int lastNameCol = reader.GetOrdinal("LastName");
            int numberOfGradesCol = reader.GetOrdinal("NumberOfGrades");

            var strings = new List<string>();

            while (reader.Read())
            {
                string firstName = reader.GetString(firstNameCol);
                string lastName = reader.GetString(lastNameCol);
                int numberOfGrades = reader.GetInt32(numberOfGradesCol);

                strings.Add($"{firstName} {lastName} | satt {numberOfGrades} betyg");
            }

            Message.DisplayListOfStrings(strings);

            UserInput.WaitForUserConfirm();
            return MenuResult.Continue;
        }
    }
}
