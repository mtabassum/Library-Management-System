namespace LibraryManagementSystem.Domain
{
    /// <summary>
    /// US phone numbers, stored as exactly 10 digits ("3135550101").
    /// Showing them as "(313) 555-0101" is the screen's job, not the database's.
    /// </summary>
    public static class PhoneNumber
    {
        public const int Length = 10;

        // "(313) 555-0101" -> "3135550101". Only 0-9 count as digits.
        public static string DigitsOnly(string? value) =>
            new((value ?? string.Empty).Where(c => c is >= '0' and <= '9').ToArray());

        public static bool IsValid(string? value) => DigitsOnly(value).Length == Length;
    }
}
