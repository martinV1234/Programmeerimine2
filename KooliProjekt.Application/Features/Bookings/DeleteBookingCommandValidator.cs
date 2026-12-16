using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
namespace KooliProjekt.Application.Features.Bookings
{
 public class DeleteBookingCommandValidator : AbstractValidator<DeleteBookingCommand>
 {
  public DeleteBookingCommandValidator(IUnitOfWork unitOfWork)
  {
   RuleFor(x => x.Id).Cascade(CascadeMode.Stop).GreaterThan(0).MustAsync((id, ct) => unitOfWork.Bookings.ExistsAsync(id, ct)).WithMessage("Record does not exist.");
   RuleFor(x => x.Id).MustAsync((id, ct) => unitOfWork.InvoiceLines.HasNoBookingAsync(id, ct)).WithMessage("Cannot delete a record with related InvoiceLines.");
  }
 }
}
