using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Labb3_AnropaDatabas.Services
{
    internal static class NameFormatHelper
    {
        public static string FormatName(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            string trimmed = input.Trim();
            return char.ToUpper(trimmed[0]) + trimmed[1..].ToLower();
        }
    }
}
