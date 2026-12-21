using System.Text.RegularExpressions;

namespace SecureStudentPortal.Api.Validation;

/// <summary>
/// Server-side input validation. Every method returns null when the value is
/// acceptable, or a short message the user can understand.
///
/// Rule from the course: "assume all input is guilty until proven otherwise",
/// and validate on the SERVER even when the browser already checks the form,
/// because the browser can be bypassed (Postman, dev tools, a script).
/// </summary>
public static class InputValidator
{
    // E-mail: something@domain.tld - a general-purpose pattern, not a perfect RFC parser.
    private static readonly Regex EmailRegex =
        new(@"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}$", RegexOptions.Compiled);

    // Student number format used by the faculty: STU-2026-001
    private static readonly Regex StudentNumberRegex =
        new(@"^STU-\d{4}-\d{3}$", RegexOptions.Compiled);

    // Egyptian mobile number: 01 followed by 0,1,2 or 5 then 8 digits.
    private static readonly Regex PhoneRegex =
        new(@"^01[0125][0-9]{8}$", RegexOptions.Compiled);

    // Egyptian national ID: exactly 14 digits.
    private static readonly Regex NationalIdRegex =
        new(@"^[0-9]{14}$", RegexOptions.Compiled);

    // Letters (any language), spaces, apostrophes, dots and dashes.
    private static readonly Regex NameRegex =
        new(@"^[\p{L}][\p{L}\s'.\-]{2,79}$", RegexOptions.Compiled);

    public const int MinPasswordLength = 8;
    public const int MaxPasswordLength = 72;   // bcrypt ignores everything after 72 bytes

    public static string? ValidateEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) return "E-mail is required.";
        var value = email.Trim();
        if (value.Length > 256) return "E-mail must be 256 characters or fewer.";
        return EmailRegex.IsMatch(value) ? null : "Enter a valid e-mail address, for example name@example.com.";
    }

    public static string? ValidatePassword(string? password)
    {
        if (string.IsNullOrEmpty(password)) return "Password is required.";
        if (password.Length < MinPasswordLength) return $"Password must be at least {MinPasswordLength} characters.";
        if (password.Length > MaxPasswordLength) return $"Password must be {MaxPasswordLength} characters or fewer.";
        if (!password.Any(char.IsUpper)) return "Password must contain at least one capital letter.";
        if (!password.Any(char.IsLower)) return "Password must contain at least one small letter.";
        if (!password.Any(char.IsDigit)) return "Password must contain at least one number.";
        return null;
    }

    public static string? ValidateFullName(string? fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName)) return "Full name is required.";
        var value = fullName.Trim();
        return NameRegex.IsMatch(value) ? null : "Full name must be 3-80 letters and contain no numbers.";
    }

    public static string? ValidateStudentNumber(string? studentNumber)
    {
        if (string.IsNullOrWhiteSpace(studentNumber)) return "Student number is required.";
        return StudentNumberRegex.IsMatch(studentNumber.Trim())
            ? null
            : "Student number must look like STU-2026-001.";
    }

    public static string? ValidatePhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return null;      // optional field
        return PhoneRegex.IsMatch(phone.Trim())
            ? null
            : "Phone must be an Egyptian mobile number such as 01012345678.";
    }

    public static string? ValidateNationalId(string? nationalId)
    {
        if (string.IsNullOrWhiteSpace(nationalId)) return "National ID is required.";
        return NationalIdRegex.IsMatch(nationalId.Trim())
            ? null
            : "National ID must be exactly 14 digits.";
    }

    public static string? ValidateAddress(string? address)
    {
        if (string.IsNullOrWhiteSpace(address)) return null;    // optional field
        return address.Trim().Length <= 200 ? null : "Address must be 200 characters or fewer.";
    }

    public static string? ValidateDepartment(string? department)
    {
        if (string.IsNullOrWhiteSpace(department)) return "Department is required.";
        var value = department.Trim();
        if (value.Length > 64) return "Department must be 64 characters or fewer.";
        return value.All(c => char.IsLetter(c) || char.IsWhiteSpace(c) || c is '-' or '&')
            ? null
            : "Department may only contain letters, spaces, '-' and '&'.";
    }

    public static string? ValidateLevel(int? level) =>
        level is >= 1 and <= 5 ? null : "Level must be between 1 and 5.";

    public static string? ValidateGpa(decimal? gpa) =>
        gpa is >= 0 and <= 4 ? null : "GPA must be between 0.00 and 4.00.";

    /// <summary>E-mails are stored and compared in lower case so "A@x.com" and "a@x.com" are one account.</summary>
    public static string NormaliseEmail(string email) => email.Trim().ToLowerInvariant();
}
