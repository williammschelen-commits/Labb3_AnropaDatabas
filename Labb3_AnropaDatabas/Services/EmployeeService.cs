using Labb3_AnropaDatabas.Models;
using MyMenuSystem;

namespace Labb3_AnropaDatabas.Services
{
    internal class EmployeeService
    {
        public static MenuResult UserGetEmployees()
        {
            var employees = DatabaseInteractionService.GetListOfType<Employee>(e => e.JobTitle);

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

                listToDisplay.Add($"{employee.EmployeeId}. {employee.FirstName} {employee.LastName} | {employee.Email} | {employee.PersonalNumber} | {employee.JobTitle.JobTitleName}");
            }

            Message.DisplayListOfStrings(listToDisplay);

            UserInput.WaitForUserConfirm();
            return MenuResult.Continue;
        }

        public static MenuResult UserAddNewEmployee()
        {
            List<JobTitle> jobTitles = DatabaseInteractionService.GetListOfType<JobTitle>();

            if (jobTitles.Count == 0)
            {
                Message.WriteLine(new Message("Inga jobbtitlar hittades.", MessageType.ERROR));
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
                Message.WriteLine(new Message("Ingen klass hittades eller valdes inte.", MessageType.ERROR));
                return MenuResult.Continue;
            }

            newEmployee.JobTitleId = selectedJobTitle.JobTitleId;

            Message.WriteLine(new Message(
                "Vill du spara det här i databasen?\n" +
                $"{newEmployee.FirstName} {newEmployee.LastName} | {newEmployee.PersonalNumber} | {newEmployee.Email} | {selectedJobTitle.JobTitleName}\n"
                , MessageType.INPUT));

            bool userConfirmation = UserInput.GetYesOrNo();

            if (userConfirmation)
            {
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
    }
}
