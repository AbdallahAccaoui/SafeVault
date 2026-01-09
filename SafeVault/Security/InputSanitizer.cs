using System.Net;
using System.Text.RegularExpressions;

namespace SafeVault.Security;

public static class InputSanitizer
{
    // Allow only letters, numbers, underscore, dot
    private static readonly Regex UsernameRegex =
        new(@"^[a-zA-Z0-9_.]{3,50}$", RegexOptions.Compiled);

    private static readonly Regex EmailRegex =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    /// <summary>
    /// Validates and sanitizes username input
    /// </summary>
    public static string SanitizeUsername(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Username is required.");

        input = input.Trim();

        if (!UsernameRegex.IsMatch(input))
            throw new ArgumentException("Username contains invalid characters.");

        // HTML encode as extra defense
        return WebUtility.HtmlEncode(input);
    }

    /// <summary>
    /// Validates and sanitizes email input
    /// </summary>
    public static string SanitizeEmail(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Email is required.");

        input = input.Trim();

        if (!EmailRegex.IsMatch(input))
            throw new ArgumentException("Invalid email format.");

        return WebUtility.HtmlEncode(input);
    }

    /// <summary>
    /// Generic HTML sanitizer for display purposes
    /// </summary>
    public static string SanitizeForHtml(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        return WebUtility.HtmlEncode(input);
    }
}
