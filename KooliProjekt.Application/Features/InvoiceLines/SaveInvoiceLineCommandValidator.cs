using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
namespace KooliProjekt.Application.Features.InvoiceLines
{
 public class SaveInvoiceLineCommandValidator : AbstractValidator<SaveInvoiceLineCommand>
 {
  public SaveInvoiceLineCommandValidator(IUnitOfWork unitOfWork)
  {
   RuleFor(x => x.Id).Cascade(CascadeMode.Stop).GreaterThanOrEqualTo(0).MustAsync((id, ct) => id == 0 ? System.Threading.Tasks.Task.FromResult(true) : unitOfWork.InvoiceLines.AnyAsync(e => e.Id == id, ct)).WithMessage("Record does not exist.");
   RuleFor(x => x.LineItem).NotEmpty().MaximumLength(255);
   RuleFor(x => x.Unit).NotEmpty().MaximumLength(20);
   RuleFor(x => x.Price).InclusiveBetween(0m, 100000m).PrecisionScale(10, 2, false);
   RuleFor(x => x.Quantity).InclusiveBetween(0.01m, 100000m).PrecisionScale(10, 2, false);
   RuleFor(x => x.Total).InclusiveBetween(0m, 1000000m).PrecisionScale(12, 2, false);
   RuleFor(x => x.Total).Equal(x => Math.Round(x.Price * x.Quantity, 2, MidpointRounding.AwayFromZero)).WithMessage("Total must equal Price multiplied by Quantity, rounded to two decimals.");
   RuleFor(x => x.BookingId).Cascade(CascadeMode.Stop).GreaterThan(0).MustAsync((id, ct) => unitOfWork.Bookings.AnyAsync(e => e.Id == id, ct)).WithMessage("Related record does not exist.");
  }
 }
}
