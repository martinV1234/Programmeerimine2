using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
namespace KooliProjekt.Application.Features.CarManufacturers
{
 public class GetCarManufacturerQueryValidator : AbstractValidator<GetCarManufacturerQuery>
 {
  public GetCarManufacturerQueryValidator(IUnitOfWork unitOfWork)
  {
   RuleFor(x => x.Id).Cascade(CascadeMode.Stop).GreaterThan(0).MustAsync((id, ct) => unitOfWork.CarManufacturers.ExistsAsync(id, ct)).WithMessage("Record does not exist.");
  }
 }
}
