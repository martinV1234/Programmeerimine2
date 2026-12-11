using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
namespace KooliProjekt.Application.Features.Users
{
 public class ListUsersQueryValidator : AbstractValidator<ListUsersQuery>
 {
  public ListUsersQueryValidator(IUnitOfWork unitOfWork)
  {
   RuleFor(x => x.Page).GreaterThan(0);
   RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
  }
 }
}
