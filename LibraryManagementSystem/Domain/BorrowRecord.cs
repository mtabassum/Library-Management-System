namespace LibraryManagementSystem.Domain
{
    public class BorrowRecord
    {
        public int Id { get; private set; }
        public int BookCopyId { get; private set; }
        public int MemberId { get; private set; }
        public DateTime IssueDate { get; private set; }
        public DateOnly DueDate { get; private set; }
        public DateTime? ReturnDate { get; private set; }
        public BorrowStatus Status { get; private set; }

        private BorrowRecord() { } 

        private BorrowRecord(int bookCopyId, int memberId, DateTime issueDate, DateOnly issueDay, DateOnly dueDate)
        {
            if (dueDate <= issueDay)
                throw new ArgumentException("Due date must be later than the issue date.", nameof(dueDate));

            BookCopyId = bookCopyId;
            MemberId = memberId;
            IssueDate = issueDate;
            DueDate = dueDate;
            Status = BorrowStatus.Borrowed;
        }

        public const int DefaultBorrowPeriodDays = 14;

        // issueDate is the moment (UTC); issueDay is that moment's calendar day at
        // the library, which the due date has to come after.
        public static BorrowRecord Create(
            int bookCopyId, int memberId, DateTime issueDate, DateOnly issueDay, DateOnly dueDate)
            => new(bookCopyId, memberId, issueDate, issueDay, dueDate);

        // Whole days only: a book due today is not overdue yet.
        public static int DaysOverdue(DateOnly dueDate, DateOnly today)
            => Math.Max(0, today.DayNumber - dueDate.DayNumber);

        public void Return(DateTime returnDate)
        { 
            if (Status != BorrowStatus.Borrowed)
                throw new InvalidOperationException("Only an active borrowing can be returned.");

            ReturnDate = returnDate;
            Status = BorrowStatus.Returned;
        }
    }

}
