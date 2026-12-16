using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
namespace KooliProjekt.Application.Features.CarManufacturers
{
 public class DeleteCarManufacturerCommandValidator : AbstractValidator<DeleteCarManufacturerCommand>
 {
  public DeleteCarManufacturerCommandValidator(IUnitOfWork unitOfWork)
  {
   RuleFor(x => x.Id).Cascade(CascadeMode.Stop).GreaterThan(0).MustAsync((id, ct) => unitOfWork.CarManufacturers.ExistsAsync(id, ct)).WithMessage("Record does not exist.");
   RuleFor(x => x.Id).MustAsync((id, ct) => unitOfWork.CarModels.HasNoCarManufacturerAsync(id, ct)).WithMessage("Cannot delete a record with related CarModels.");
  }
 }
}
