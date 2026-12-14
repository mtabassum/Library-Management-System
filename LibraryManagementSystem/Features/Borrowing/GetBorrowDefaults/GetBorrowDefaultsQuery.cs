using MediatR;

namespace LibraryManagementSystem.Features.Borrowing.GetBorrowDefaults;

// What the Issue screen starts with before the librarian changes anything.
public sealed record GetBorrowDefaultsQuery : IRequest<GetBorrowDefaultsResult>;
