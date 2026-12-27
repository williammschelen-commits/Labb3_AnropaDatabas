using Labb3_AnropaDatabas.Models;
using MyMenuSystem;

namespace Labb3_AnropaDatabas.Services
{
    internal static class GradeService
    {
        enum GradeType
        {
            A,
            B,
            C,
            D,
            E,
            F
        }

        private static GradeType? GetUserGradeInput()
        {
            Message.WriteLine(new Message("Ange betyg:", MessageType.INPUT));
            string grade = UserInput.GetString();
            if (Enum.TryParse<GradeType>(grade, true, out GradeType validGrade))
            {
                return validGrade;
            }
            else
            {
                Message.WriteLine(new Message("Felaktigt format.", MessageType.ERROR));
                return null;
            }
        }

        public static bool SetGrade(StudentCourse studentCourse)
        {
            try
            {
                Grade? grade = studentCourse.Grades.FirstOrDefault();

                if (grade != null)
                {
                    Message.WriteLine(new Message(
                        $"Det här betyget har redan satts ({grade.Grade1}), vill du skriva över det?\n",
                        MessageType.INPUT));

                    bool overrideGrade = UserInput.GetYesOrNo();

                    if (!overrideGrade)
                        return false;
                }

                GradeType? userSetGrade = GetUserGradeInput();

                if (userSetGrade == null)
                {
                    Message.WriteLine(new Message("Felaktig inmatning, avbryter.", MessageType.ERROR));
                    return false;
                }

                string newGradeAsString = userSetGrade.ToString();

                if (grade != null)
                {
                    grade.Grade1 = newGradeAsString;
                    grade.GradeDate = DateOnly.FromDateTime(DateTime.Today);

                    DatabaseInteractionService.UpdateDatabase(grade);
                }
                else
                {
                    grade = new Grade
                    {
                        StudentCourseId = studentCourse.StudentCourseId,
                        EmployeeId = 1,
                        Grade1 = newGradeAsString,
                        GradeDate = DateOnly.FromDateTime(DateTime.Today)
                    };

                    DatabaseInteractionService.AddToDatabase(grade);
                }

                return true;
            }
            catch (Exception ex)
            {
                Message.WriteLine(new Message(
                    $"Ett fel uppstod: {ex.Message}", MessageType.ERROR));

                return false;
            }
        }
    }
}
