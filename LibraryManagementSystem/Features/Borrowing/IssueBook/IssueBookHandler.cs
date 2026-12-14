using LibraryManagementSystem.Abstractions;
using LibraryManagementSystem.Domain;
using MediatR;

namespace LibraryManagementSystem.Features.Borrowing.IssueBook;

public sealed class IssueBookHandler
    : IRequestHandler<IssueBookCommand, Result<IssueBookResult>>
{
    private const int BorrowLimit = 5;

    private readonly IBookCopyRepository _bookCopies;
    private readonly IMemberRepository _members;
    private readonly IBorrowRecordRepository _borrowRecords;
    private readonly IUnitOfWork _unitOfWork;

    private readonly LibraryClock _clock;

    public IssueBookHandler(
        IBookCopyRepository bookCopies,
        IMemberRepository members,
        IBorrowRecordRepository borrowRecords,
        IUnitOfWork unitOfWork,
        LibraryClock clock)
    {
        _bookCopies = bookCopies;
        _members = members;
        _borrowRecords = borrowRecords;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<Result<IssueBookResult>> Handle(
        IssueBookCommand command, CancellationToken cancellationToken)
    {
        var copy = await _bookCopies.GetByIdAsync(command.BookCopyId, cancellationToken);
        if (copy is null)
            return Result.Failure<IssueBookResult>(BorrowingErrors.CopyNotFound(command.BookCopyId));

        var member = await _members.GetByIdAsync(command.MemberId, cancellationToken);
        if (member is null)
            return Result.Failure<IssueBookResult>(BorrowingErrors.MemberNotFound(command.MemberId));

        if (!member.IsActive)
            return Result.Failure<IssueBookResult>(BorrowingErrors.MemberInactive(member.MemberCode));

        var activeBorrows = await _borrowRecords.CountActiveByMemberAsync(member.Id, cancellationToken);
        if (activeBorrows >= BorrowLimit)
            return Result.Failure<IssueBookResult>(BorrowingErrors.BorrowLimitReached());

        if (!copy.IsAvailable)
            return Result.Failure<IssueBookResult>(BorrowingErrors.CopyUnavailable(copy.CopyCode));

        var issueDate = _clock.UtcNow;
        var issueDay = _clock.ToLibraryDate(issueDate);
        var dueDate = command.DueDate ?? issueDay.AddDays(BorrowRecord.DefaultBorrowPeriodDays);

        if (dueDate <= issueDay)
            return Result.Failure<IssueBookResult>(BorrowingErrors.DueDateNotAfterIssueDate());

        copy.MarkAsBorrowed(); 

        var record = BorrowRecord.Create(copy.Id, member.Id, issueDate, issueDay, dueDate);
        _borrowRecords.Add(record);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new IssueBookResult(
            record.Id, copy.Id, member.Id, member.MemberCode, record.IssueDate, record.DueDate));
    }
}