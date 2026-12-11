using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
namespace KooliProjekt.Application.Features.Bookings
{
 public class GetBookingQueryValidator : AbstractValidator<GetBookingQuery>
 {
  public GetBookingQueryValidator(IUnitOfWork unitOfWork)
  {
   RuleFor(x => x.Id).Cascade(CascadeMode.Stop).GreaterThan(0).MustAsync((id, ct) => unitOfWork.Bookings.AnyAsync(e => e.Id == id, ct)).WithMessage("Record does not exist.");
  }
 }
}
