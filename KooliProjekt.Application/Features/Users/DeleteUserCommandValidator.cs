using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
namespace KooliProjekt.Application.Features.Users
{
 public class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
 {
  public DeleteUserCommandValidator(IUnitOfWork unitOfWork)
  {
   RuleFor(x => x.Id).Cascade(CascadeMode.Stop).GreaterThan(0).MustAsync((id, ct) => unitOfWork.Users.AnyAsync(e => e.Id == id, ct)).WithMessage("Record does not exist.");
   RuleFor(x => x.Id).MustAsync((id, ct) => unitOfWork.Bookings.AllAsync(e => e.UserId != id, ct)).WithMessage("Cannot delete a record with related Bookings.");
   RuleFor(x => x.Id).MustAsync((id, ct) => unitOfWork.Invoices.AllAsync(e => e.UserId != id, ct)).WithMessage("Cannot delete a record with related Invoices.");
  }
 }
}
