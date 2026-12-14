using LibraryManagementSystem.Abstractions;
using LibraryManagementSystem.Domain;
using MediatR;

namespace LibraryManagementSystem.Features.Borrowing.GetBorrowDefaults;

public sealed class GetBorrowDefaultsHandler
    : IRequestHandler<GetBorrowDefaultsQuery, GetBorrowDefaultsResult>
{
    private readonly LibraryClock _clock;

    public GetBorrowDefaultsHandler(LibraryClock clock) => _clock = clock;

    public Task<GetBorrowDefaultsResult> Handle(
        GetBorrowDefaultsQuery query, CancellationToken cancellationToken)
    {
        var days = BorrowRecord.DefaultBorrowPeriodDays;

        return Task.FromResult(
            new GetBorrowDefaultsResult(_clock.Today.AddDays(days), days));
    }
}
