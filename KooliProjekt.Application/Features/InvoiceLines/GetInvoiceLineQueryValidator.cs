using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
namespace KooliProjekt.Application.Features.InvoiceLines
{
 public class GetInvoiceLineQueryValidator : AbstractValidator<GetInvoiceLineQuery>
 {
  public GetInvoiceLineQueryValidator(IUnitOfWork unitOfWork)
  {
   RuleFor(x => x.Id).Cascade(CascadeMode.Stop).GreaterThan(0).MustAsync((id, ct) => unitOfWork.InvoiceLines.AnyAsync(e => e.Id == id, ct)).WithMessage("Record does not exist.");
  }
 }
}
