namespace LibraryManagementSystem.Domain
{
    public class Member
    {
        public int Id { get; private set; }
        public string MemberCode { get; private set; } = null!;
        public string Name { get; private set; } = null!;
        public string Phone { get; private set; } = null!;
        public string Address { get; private set; } = null!;
        public MemberStatus Status { get; private set; }

        public bool IsActive => Status == MemberStatus.Active;

        public const int MaxActiveBorrowings = 5;

        private Member() { }

        public Member(string memberCode, string name, string phone, string address)
        {
            var digits = PhoneNumber.DigitsOnly(phone);
            if (digits.Length != PhoneNumber.Length)
                throw new ArgumentException(
                    $"A phone number must have exactly {PhoneNumber.Length} digits.", nameof(phone));

            MemberCode = memberCode;
            Name = name;
            Phone = phone;
            Address = address;
            Status = MemberStatus.Active;
        }
        public void Deactivate() => Status = MemberStatus.Inactive;

        public void Reactivate() => Status = MemberStatus.Active;
    }
}
