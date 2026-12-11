using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
namespace KooliProjekt.Application.Features.CarModels
{
 public class ListCarModelsQueryValidator : AbstractValidator<ListCarModelsQuery>
 {
  public ListCarModelsQueryValidator(IUnitOfWork unitOfWork)
  {
   RuleFor(x => x.Page).GreaterThan(0);
   RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
  }
 }
}
