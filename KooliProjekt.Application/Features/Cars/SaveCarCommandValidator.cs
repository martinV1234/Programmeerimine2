using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
namespace KooliProjekt.Application.Features.Cars
{
 public class SaveCarCommandValidator : AbstractValidator<SaveCarCommand>
 {
  public SaveCarCommandValidator(IUnitOfWork unitOfWork)
  {
   RuleFor(x => x.Id).Cascade(CascadeMode.Stop).GreaterThanOrEqualTo(0).MustAsync((id, ct) => id == 0 ? System.Threading.Tasks.Task.FromResult(true) : unitOfWork.Cars.ExistsAsync(id, ct)).WithMessage("Record does not exist.");
   RuleFor(x => x.RegistrationNo).NotEmpty().MaximumLength(20);
   RuleFor(x => x.RegistrationNo).MustAsync((x, value, ct) => unitOfWork.Cars.IsRegistrationAvailableAsync(value, x.Id, ct)).WithMessage("Value already exists.");
   RuleFor(x => x.CarModelId).Cascade(CascadeMode.Stop).GreaterThan(0).MustAsync((id, ct) => unitOfWork.CarModels.ExistsAsync(id, ct)).WithMessage("Related record does not exist.");
  }
 }
}
