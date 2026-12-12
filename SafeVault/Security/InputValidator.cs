
using System.Text.RegularExpressions;

namespace SafeVault.Security;

public static class InputValidator
{
    public static bool IsValidXSSInput(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        return !Regex.IsMatch(
            input,
            @"<\s*script\b",
            RegexOptions.IgnoreCase);
    }
}
