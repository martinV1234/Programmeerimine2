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
   RuleFor(x => x.Id).Cascade(CascadeMode.Stop).GreaterThan(0).MustAsync((id, ct) => unitOfWork.CarManufacturers.AnyAsync(e => e.Id == id, ct)).WithMessage("Record does not exist.");
   RuleFor(x => x.Id).MustAsync((id, ct) => unitOfWork.CarModels.AllAsync(e => e.CarManufacturerId != id, ct)).WithMessage("Cannot delete a record with related CarModels.");
  }
 }
}
