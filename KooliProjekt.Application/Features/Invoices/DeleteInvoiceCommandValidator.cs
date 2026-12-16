using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
namespace KooliProjekt.Application.Features.Invoices
{
 public class DeleteInvoiceCommandValidator : AbstractValidator<DeleteInvoiceCommand>
 {
  public DeleteInvoiceCommandValidator(IUnitOfWork unitOfWork)
  {
   RuleFor(x => x.Id).Cascade(CascadeMode.Stop).GreaterThan(0).MustAsync((id, ct) => unitOfWork.Invoices.ExistsAsync(id, ct)).WithMessage("Record does not exist.");
   RuleFor(x => x.Id).MustAsync((id, ct) => unitOfWork.InvoiceLines.HasNoInvoiceAsync(id, ct)).WithMessage("Cannot delete an invoice with lines.");
  }
 }
}
