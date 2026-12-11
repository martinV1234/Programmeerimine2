using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.InvoiceLines
{
    public class DeleteInvoiceLineCommandHandler : IRequestHandler<DeleteInvoiceLineCommand, OperationResult>
    {
        private readonly InvoiceLineRepository _repository;

        public DeleteInvoiceLineCommandHandler(InvoiceLineRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(DeleteInvoiceLineCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            await _repository.DeleteAsync(item => item.Id == request.Id, cancellationToken);
            return result;
        }
    }
}
