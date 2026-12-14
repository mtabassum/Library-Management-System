using MediatR;
using LibraryManagementSystem.Abstractions;
using LibraryManagementSystem.Domain;

namespace LibraryManagementSystem.Features.Borrowing.FindActiveBorrowings;

public sealed class FindActiveBorrowingsHandler
    : IRequestHandler<FindActiveBorrowingsQuery, FindActiveBorrowingsResult>
{
    private readonly IBorrowRecordRepository _borrowRecords;

    private readonly LibraryClock _clock;

    public FindActiveBorrowingsHandler(
        IBorrowRecordRepository borrowRecords,
        LibraryClock clock)
    {
        _borrowRecords = borrowRecords;
        _clock = clock;
    }

    public async Task<FindActiveBorrowingsResult> Handle(
        FindActiveBorrowingsQuery query, CancellationToken cancellationToken)
    {
        var borrowings = await _borrowRecords.GetActiveBorrowingsAsync(
            query.Field, query.Term, cancellationToken);

        var today = _clock.Today;
        var withOverdue = borrowings
            .Select(borrowing => borrowing with
            {
                DaysOverdue = BorrowRecord.DaysOverdue(borrowing.DueDate, today)
            })
            .ToList();

        return new FindActiveBorrowingsResult(withOverdue);
    }
}
