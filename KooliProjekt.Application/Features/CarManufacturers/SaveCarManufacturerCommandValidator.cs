using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
namespace KooliProjekt.Application.Features.CarManufacturers
{
 public class SaveCarManufacturerCommandValidator : AbstractValidator<SaveCarManufacturerCommand>
 {
  public SaveCarManufacturerCommandValidator(IUnitOfWork unitOfWork)
  {
   RuleFor(x => x.Id).Cascade(CascadeMode.Stop).GreaterThanOrEqualTo(0).MustAsync((id, ct) => id == 0 ? System.Threading.Tasks.Task.FromResult(true) : unitOfWork.CarManufacturers.AnyAsync(e => e.Id == id, ct)).WithMessage("Record does not exist.");
   RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
   RuleFor(x => x.Name).MustAsync((x, value, ct) => unitOfWork.CarManufacturers.AllAsync(e => e.Id == x.Id || e.Name != value, ct)).WithMessage("Value already exists.");
  }
 }
}
