using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public record RegisterCommand(string Name, string Phone, string Email, string Password)
    : IRequest<OperationResult>;

public class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Name).NotEmpty().Length(2, 25);
        RuleFor(x => x.Phone).NotEmpty().Length(5, 20);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(254);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(255);
    }
}

public sealed class RegisterHandler(ApplicationDbContext db)
    : IRequestHandler<RegisterCommand, OperationResult>
{
    public async Task<OperationResult> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken
    )
    {
        var result = new OperationResult();
        var email = request.Email.Trim();
        if (await db.Users.AnyAsync(x => x.Email == email, cancellationToken))
            return result.AddError("E-posti aadress on juba kasutusel.");
        db.Users.Add(
            new User
            {
                Name = request.Name.Trim(),
                Phone = request.Phone.Trim(),
                Email = email,
                Password = PasswordHelper.Hash(request.Password),
                IsAdmin = false,
            }
        );
        await db.SaveChangesAsync(cancellationToken);
        return result;
    }
}
