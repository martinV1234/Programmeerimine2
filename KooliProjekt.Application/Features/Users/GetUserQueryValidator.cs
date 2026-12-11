using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
namespace KooliProjekt.Application.Features.Users
{
 public class GetUserQueryValidator : AbstractValidator<GetUserQuery>
 {
  public GetUserQueryValidator(IUnitOfWork unitOfWork)
  {
   RuleFor(x => x.Id).Cascade(CascadeMode.Stop).GreaterThan(0).MustAsync((id, ct) => unitOfWork.Users.AnyAsync(e => e.Id == id, ct)).WithMessage("Record does not exist.");
  }
 }
}
