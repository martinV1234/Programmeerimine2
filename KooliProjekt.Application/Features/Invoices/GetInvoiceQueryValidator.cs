using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
namespace KooliProjekt.Application.Features.Invoices
{
 public class GetInvoiceQueryValidator : AbstractValidator<GetInvoiceQuery>
 {
  public GetInvoiceQueryValidator(IUnitOfWork unitOfWork)
  {
   RuleFor(x => x.Id).Cascade(CascadeMode.Stop).GreaterThan(0).MustAsync((id, ct) => unitOfWork.Invoices.AnyAsync(e => e.Id == id, ct)).WithMessage("Record does not exist.");
  }
 }
}
