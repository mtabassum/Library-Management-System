using LibraryManagementSystem.Abstractions.Validation;
using LibraryManagementSystem.Features.Borrowing.IssueBook;
using LibraryManagementSystem.Features.Members.FindMembers;
using LibraryManagementSystem.Features.Members.RegisterMember;
using LibraryManagementSystem.Infrastructure.Behaviors;
using LibraryManagementSystem.Abstractions;

namespace LibraryManagementSystem.Extensions
{
    /// <summary>
    /// MediatR and its pipeline. This is where the validation
    /// behavior goes when it is added.
    /// </summary>
    public static class ApplicationExtensions
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection services, IConfiguration configuration)
        {
            var zoneId = configuration["Library:TimeZone"]
                ?? throw new InvalidOperationException("Library:TimeZone is not configured.");
            var zone = TimeZoneInfo.FindSystemTimeZoneById(zoneId);

            services.AddSingleton(TimeProvider.System);
            services.AddSingleton(provider =>
                new LibraryClock(provider.GetRequiredService<TimeProvider>(), zone));
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);

                cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });
            services.AddScoped<IValidator<IssueBookCommand>, IssueBookCommandValidator>();
            services.AddScoped<IValidator<FindMembersQuery>, FindMembersQueryValidator>();
            services.AddScoped<IValidator<RegisterMemberCommand>, RegisterMemberCommandValidator>();

            return services;
        }
    }
}
