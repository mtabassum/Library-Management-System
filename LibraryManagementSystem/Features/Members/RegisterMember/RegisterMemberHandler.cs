using LibraryManagementSystem.Abstractions;
using LibraryManagementSystem.Domain;
using MediatR;

namespace LibraryManagementSystem.Features.Members.RegisterMember;

public sealed class RegisterMemberHandler
    : IRequestHandler<RegisterMemberCommand, Result<RegisterMemberResult>>
{
    private readonly IMemberRepository _members;
    private readonly IMemberCodeGenerator _codeGenerator;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterMemberHandler(
        IMemberRepository members,
        IMemberCodeGenerator codeGenerator,
        IUnitOfWork unitOfWork)
    {
        _members = members;
        _codeGenerator = codeGenerator;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<RegisterMemberResult>> Handle(
        RegisterMemberCommand command, CancellationToken cancellationToken)
    {
        var code = await _codeGenerator.NextAsync(cancellationToken);

        var member = new Member(code, command.Name.Trim(), command.Phone, command.Address.Trim());

        _members.Add(member);

        await _unitOfWork.SaveChangesAsync(cancellationToken); 

        return Result.Success(new RegisterMemberResult(member.Id, member.MemberCode));
    }
}

