using LibraryManagementSystem.Abstractions.Validation;
using LibraryManagementSystem.Domain;

namespace LibraryManagementSystem.Features.Members.RegisterMember;
    public sealed class RegisterMemberCommandValidator : IValidator<RegisterMemberCommand>
    {
        public IEnumerable<ValidationFailure> Validate(RegisterMemberCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.Name))
                yield return new ValidationFailure(nameof(command.Name), "Enter the member's name.");
            else if (command.Name.Trim().Length > MemberLimits.NameMaxLength)
                yield return new ValidationFailure(nameof(command.Name),
                    $"Name must be {MemberLimits.NameMaxLength} characters or fewer.");

            if (!PhoneNumber.IsValid(command.Phone))
                yield return new ValidationFailure(nameof(command.Phone),
                    $"Enter a {PhoneNumber.Length}-digit phone number.");

            if (string.IsNullOrWhiteSpace(command.Address))
                yield return new ValidationFailure(nameof(command.Address), "Enter the member's address.");
            else if (command.Address.Trim().Length > MemberLimits.AddressMaxLength)
                yield return new ValidationFailure(nameof(command.Address),
                    $"Address must be {MemberLimits.AddressMaxLength} characters or fewer.");
        }
    }

