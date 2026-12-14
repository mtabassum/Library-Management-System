using LibraryManagementSystem.Abstractions;
using LibraryManagementSystem.Domain;
using MediatR;

namespace LibraryManagementSystem.Features.Books.GetBookDetails;
public sealed class GetBookDetailsHandler
    : IRequestHandler<GetBookDetailsQuery, Result<GetBookDetailsResult>>
{
    private readonly IBookRepository _books;
    private readonly IBookCopyRepository _copies;
    private readonly LibraryClock _clock;
    public GetBookDetailsHandler(
        IBookRepository books,
        IBookCopyRepository copies,
        LibraryClock clock)
    {
        _books = books;
        _copies = copies;
        _clock = clock;
    }

    public async Task<Result<GetBookDetailsResult>> Handle(
       GetBookDetailsQuery query,
        CancellationToken cancellationToken)
    {
        var book = await _books.GetInfoAsync(query.BookId, cancellationToken);
        if (book is null)
            return Result.Failure<GetBookDetailsResult>(BookErrors.BookNotFound(query.BookId));

        var copies = await _copies.GetCopiesForBookAsync(query.BookId, cancellationToken);

        var available = copies.Count(copy => copy.Status == BookCopyStatus.Available);
        var borrowed = copies.Count(copy => copy.Status == BookCopyStatus.Borrowed);

        // Only copies with an active borrow record carry a due date, so this is
        // "the borrowed copy that is due back first". Min over DateTime? returns
        // null when no copy has one.
        var earliestDue = copies.Min(copy => copy.DueDate);

        // A due date is already a calendar day, so it is compared with today at
        // the library. Whole days only -- a copy due today is not yet overdue.
        // Same rule as GetMemberDetailsHandler.
        var today = _clock.Today;

        NextAvailability? next =
            available > 0 ? NextAvailability.Now
            : earliestDue is null ? null
            : DateOnly.FromDateTime(earliestDue.Value) < today ? NextAvailability.Overdue
            : NextAvailability.DueBack;

        var summary = new GetBookDetailsResult.Availability(
            TotalCopies: copies.Count,
            AvailableCopies: available,
            BorrowedCopies: borrowed,
            NextAvailable: next,
            EarliestDueDate: next is NextAvailability.Now ? null : earliestDue);

        var items = copies
            .Select(copy => new GetBookDetailsResult.CopyItem(
                copy.CopyId,
                copy.CopyCode,
                copy.Status.ToString(),
                copy.BorrowerName,
                copy.MemberId,
                copy.DueDate))
            .ToList();

        return Result.Success(new GetBookDetailsResult(book, summary, items));
    }
}
