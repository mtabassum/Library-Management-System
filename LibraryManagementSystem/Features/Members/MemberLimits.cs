namespace LibraryManagementSystem.Features.Members;
    /// <summary>
    /// Input and storage limits for member fields.
    /// Used by MemberConfiguration (column sizes) and the member validators
    /// (error messages), so the database and the 400 response always agree.
    /// The frontend form mirrors these in AddMemberForm.tsx.
    /// </summary>
    public static class MemberLimits
    {
        public const int NameMaxLength = 100;
        public const int AddressMaxLength = 250;
    }

