using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public record ProfileDto(int Id, string Name, string Phone, string Email);

public record MyProfileQuery : IRequest<OperationResult<ProfileDto>>;

public record UpdateMyProfileCommand(string Name, string Phone, string Email)
    : IRequest<OperationResult>;

public class UpdateMyProfileValidator : AbstractValidator<UpdateMyProfileCommand>
{
    public UpdateMyProfileValidator()
    {
        RuleFor(x => x.Name).NotEmpty().Length(2, 25);
        RuleFor(x => x.Phone).NotEmpty().Length(5, 20);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(254);
    }
}

public sealed class ProfileHandler(ApplicationDbContext db, IUserProvider user)
    : IRequestHandler<MyProfileQuery, OperationResult<ProfileDto>>,
        IRequestHandler<UpdateMyProfileCommand, OperationResult>
{
    private int UserId => user.UserId() ?? 0;

    public async Task<OperationResult<ProfileDto>> Handle(
        MyProfileQuery request,
        CancellationToken cancellationToken
    ) =>
        new(
            await db
                .Users.AsNoTracking()
                .Where(account => account.Id == UserId)
                .Select(account => new ProfileDto(
                    account.Id,
                    account.Name,
                    account.Phone,
                    account.Email
                ))
                .FirstOrDefaultAsync(cancellationToken)
        );

    public async Task<OperationResult> Handle(
        UpdateMyProfileCommand request,
        CancellationToken cancellationToken
    )
    {
        var result = new OperationResult();
        var account = await db.Users.FirstOrDefaultAsync(x => x.Id == UserId, cancellationToken);
        if (account == null)
            return result.AddError("Kasutajat ei leitud.");
        var email = request.Email.Trim();
        if (await db.Users.AnyAsync(x => x.Id != UserId && x.Email == email, cancellationToken))
            return result.AddError("E-posti aadress on juba kasutusel.");
        account.Name = request.Name.Trim();
        account.Phone = request.Phone.Trim();
        account.Email = email;
        await db.SaveChangesAsync(cancellationToken);
        return result;
    }
}
