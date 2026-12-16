using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Invoices
{
    public class GetInvoiceQueryHandler : IRequestHandler<GetInvoiceQuery, OperationResult<InvoiceDto>>
    {
        private readonly InvoiceRepository _repository;

        public GetInvoiceQueryHandler(InvoiceRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<InvoiceDto>> Handle(GetInvoiceQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<InvoiceDto>();
            var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
            response.Value = item == null ? null : new InvoiceDto
                {
                    Id = item.Id,
                    InvoiceDate = item.InvoiceDate,
                    DueDate = item.DueDate,
                    IsPaid = item.IsPaid,
                    UserName = item.User.Name,
                    UserId = item.UserId,
                    UserEmail = item.User.Email,
                    Total = item.InvoiceLines.Sum(line => (decimal?)line.Total) ?? 0m,
                    Lines = item.InvoiceLines.OrderBy(line => line.Id).Select(line => new InvoiceLineListItemDto { Id = line.Id, LineItem = line.LineItem, Price = line.Price, Unit = line.Unit, Quantity = line.Quantity, Total = line.Total, BookingId = line.BookingId, RegistrationNo = line.Booking.Car.RegistrationNo }).ToList()
                };

            return response;
        }
    }
}

