using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

using System.Linq;

namespace KooliProjekt.Application.Features.InvoiceLines
{
    public class SaveInvoiceLineCommandHandler : IRequestHandler<SaveInvoiceLineCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveInvoiceLineCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(SaveInvoiceLineCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            if (!await _unitOfWork.Bookings.AnyAsync(item => item.Id == request.BookingId, cancellationToken))
            {
                return result.AddPropertyError("BookingId", "Cannot find related record with ID " + request.BookingId);
            }
            var entity = new InvoiceLine();
            if (request.Id == 0)
            {
                _unitOfWork.InvoiceLines.Add(entity);
            }
            else
            {
                entity = await _unitOfWork.InvoiceLines.GetByIdAsync(request.Id, cancellationToken);
                if (entity == null)
                {
                    return result.AddPropertyError("Id", "Cannot find record with ID " + request.Id);
                }
            }
            entity.LineItem = request.LineItem;
            entity.Price = request.Price;
            entity.Unit = request.Unit;
            entity.Quantity = request.Quantity;
            entity.Total = request.Total;
            entity.BookingId = request.BookingId;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}
