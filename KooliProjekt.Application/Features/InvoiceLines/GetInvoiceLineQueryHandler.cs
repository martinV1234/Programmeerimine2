using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.InvoiceLines
{
    public class GetInvoiceLineQueryHandler : IRequestHandler<GetInvoiceLineQuery, OperationResult<InvoiceLineDto>>
    {
        private readonly InvoiceLineRepository _repository;

        public GetInvoiceLineQueryHandler(InvoiceLineRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<InvoiceLineDto>> Handle(GetInvoiceLineQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<InvoiceLineDto>();
            var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
            response.Value = item == null ? null : new InvoiceLineDto
                {
                    Id = item.Id,
                    LineItem = item.LineItem,
                    Price = item.Price,
                    Unit = item.Unit,
                    Quantity = item.Quantity,
                    Total = item.Total,
                    BookingId = item.BookingId,
                    RegistrationNo = item.Booking.Car.RegistrationNo,
                    Started = item.Booking.Started,
                    Finished = item.Booking.Finished
                };

            return response;
        }
    }
}

