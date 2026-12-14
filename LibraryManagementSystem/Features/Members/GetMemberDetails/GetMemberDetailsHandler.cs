using MediatR;
using LibraryManagementSystem.Abstractions;

namespace LibraryManagementSystem.Features.Members.GetMemberDetails;

// Loads the profile, then every borrowing the member has ever had, and splits
// that one list into "out now" and "history". Overdue is derived here rather
// than read from BorrowStatus, so the screen stays correct whether or not a
// record is ever transitioned to an overdue state later.
public sealed class GetMemberDetailsHandler
    : IRequestHandler<GetMemberDetailsQuery, Result<GetMemberDetailsResult>>
{
    private readonly IMemberRepository _members;
    private readonly IBorrowRecordRepository _borrowRecords;
    private readonly LibraryClock _clock;
    public GetMemberDetailsHandler(
        IMemberRepository members,
        IBorrowRecordRepository borrowRecords,
        LibraryClock clock)
    {
        _members = members;
        _borrowRecords = borrowRecords;
        _clock = clock;
    }

    public async Task<Result<GetMemberDetailsResult>> Handle(
        GetMemberDetailsQuery query,
        CancellationToken cancellationToken)
    {
        var profile = await _members.GetProfileAsync(query.MemberId, cancellationToken);
        if (profile is null)
            return Result.Failure<GetMemberDetailsResult>(MemberErrors.MemberNotFound(query.MemberId));

        var borrowings = await _borrowRecords.GetBorrowingsForMemberAsync(
            query.MemberId, cancellationToken);

        // Today at the library. Whole days only -- a book due today is not yet
        // overdue.
        var today = _clock.Today;

        // An open borrowing is one with no return date. Equivalent to
        // Status == Borrowed, since BorrowRecord.Return sets both, but this way
        // an overdue record can never fall out of the list the librarian needs.
        var currentlyBorrowed = borrowings
            .Where(borrowing => borrowing.ReturnDate is null)
            .OrderBy(borrowing => borrowing.DueDate)
            .Select(borrowing => new GetMemberDetailsResult.CurrentBorrowing(
                borrowing.BorrowRecordId,
                borrowing.BookCopyId,
                borrowing.CopyCode,
                borrowing.Title,
                borrowing.Author,
                borrowing.IssueDate,
                borrowing.DueDate,
                IsOverdue: DateOnly.FromDateTime(borrowing.DueDate) < today,
                DaysOverdue: Math.Max(0,
                    today.DayNumber - DateOnly.FromDateTime(borrowing.DueDate).DayNumber)))
            .ToList();

        var history = borrowings
            .Where(borrowing => borrowing.ReturnDate is not null)
            .OrderByDescending(borrowing => borrowing.ReturnDate)
            .Select(borrowing => new GetMemberDetailsResult.HistoryEntry(
                borrowing.BorrowRecordId,
                borrowing.CopyCode,
                borrowing.Title,
                borrowing.Author,
                borrowing.IssueDate,
                borrowing.DueDate,
                borrowing.ReturnDate,
                WasReturnedLate: _clock.ToLibraryDate(borrowing.ReturnDate!.Value)
                    > DateOnly.FromDateTime(borrowing.DueDate)))
            .ToList();

        var summary = new GetMemberDetailsResult.Summary(
            CurrentlyBorrowed: currentlyBorrowed.Count,
            Overdue: currentlyBorrowed.Count(borrowing => borrowing.IsOverdue),
            TotalBorrowed: borrowings.Count);

        return Result.Success(new GetMemberDetailsResult(profile, summary, currentlyBorrowed, history));
    }
}
