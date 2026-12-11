using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
namespace KooliProjekt.Application.Features.CarManufacturers
{
 public class ListCarManufacturersQueryValidator : AbstractValidator<ListCarManufacturersQuery>
 {
  public ListCarManufacturersQueryValidator(IUnitOfWork unitOfWork)
  {
   RuleFor(x => x.Page).GreaterThan(0);
   RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
  }
 }
}
