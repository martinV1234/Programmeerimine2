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
   RuleFor(x => x.Id).Cascade(CascadeMode.Stop).GreaterThan(0).MustAsync((id, ct) => unitOfWork.Bookings.AnyAsync(e => e.Id == id, ct)).WithMessage("Record does not exist.");
   RuleFor(x => x.Id).MustAsync((id, ct) => unitOfWork.InvoiceLines.AllAsync(e => e.BookingId != id, ct)).WithMessage("Cannot delete a record with related InvoiceLines.");
  }
 }
}
