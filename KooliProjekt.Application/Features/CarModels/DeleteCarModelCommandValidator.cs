using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
namespace KooliProjekt.Application.Features.CarModels
{
 public class DeleteCarModelCommandValidator : AbstractValidator<DeleteCarModelCommand>
 {
  public DeleteCarModelCommandValidator(IUnitOfWork unitOfWork)
  {
   RuleFor(x => x.Id).Cascade(CascadeMode.Stop).GreaterThan(0).MustAsync((id, ct) => unitOfWork.CarModels.AnyAsync(e => e.Id == id, ct)).WithMessage("Record does not exist.");
   RuleFor(x => x.Id).MustAsync((id, ct) => unitOfWork.Cars.AllAsync(e => e.CarModelId != id, ct)).WithMessage("Cannot delete a record with related Cars.");
  }
 }
}
