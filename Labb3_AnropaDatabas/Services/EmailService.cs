using MyMenuSystem;
using System;
using System.Collections.Generic;
using System.Text;

namespace Labb3_AnropaDatabas.Services
{
    internal static class EmailService
    {
        public static bool LooksLikeEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            int atIndex = email.IndexOf('@');
            if (atIndex <= 0 || atIndex != email.LastIndexOf('@'))
                return false;

            string domain = email[(atIndex + 1)..];
            int dotIndex = domain.LastIndexOf('.');

            return dotIndex > 0 && dotIndex < domain.Length - 1;
        }

        public static string GetEmail(string from = "personalens")
        {
            string email = "";

            while (true)
            {
                Message.WriteLine(new Message($"Ange {from} email:", MessageType.INPUT));

                email = UserInput.GetString().ToLowerInvariant();

                if (LooksLikeEmail(email))
                {
                    return email;
                }

                Message.WriteLine(new Message("Felaktig email inmatning.", MessageType.ERROR));
            }
        }
    }
}
