namespace LibraryManagementSystem.Features.Borrowing.GetBorrowDefaults;

public sealed record GetBorrowDefaultsResult(DateOnly DefaultDueDate, int BorrowPeriodDays);
