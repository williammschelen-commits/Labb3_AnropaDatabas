using MyMenuSystem;
using System.Globalization;

namespace Labb3_AnropaDatabas.Services
{
    internal static class PersonalNumberService
    {
        public static bool IsValidPersonalNumber(string input)
        {
            if (string.IsNullOrEmpty(input) || input.Length != 12 || !input.All(char.IsAsciiDigit))
                return false;

            if (!DateTime.TryParseExact(input[..8], "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                return false;


            return true;
        }

        public static bool IsValidPersonalNumberSqlQuery(string input) => SqlService.VerifyPersonalNumberWithSqlQuery(input);

        public static string GetValidPersonalNumber(string from = "personalens")
        {
            string personalNumber = "";
            
            while (true)
            {
                Message.WriteLine(new Message($"Ange {from} personnummer (YYYYMMDDXXXX):", MessageType.INPUT));

                personalNumber = UserInput.GetString();

                Message.WriteLine(new Message("Verifierar.").SetColor(ConsoleColor.Green));
                // I verify both ways for the assignment.
                if (IsValidPersonalNumberSqlQuery(personalNumber) && IsValidPersonalNumber(personalNumber))
                {
                    return personalNumber;
                }

                Message.WriteLine(new Message($"Felaktigt format, använd --> (YYYYMMDDXXXX)", MessageType.ERROR));
            }
        }
    }
}
