using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.InvoiceLines
{
    public class ListInvoiceLinesQueryHandler : IRequestHandler<ListInvoiceLinesQuery, OperationResult<PagedResult<InvoiceLineListItemDto>>>
    {
        private readonly InvoiceLineRepository _repository;

        public ListInvoiceLinesQueryHandler(InvoiceLineRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<PagedResult<InvoiceLineListItemDto>>> Handle(ListInvoiceLinesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<InvoiceLineListItemDto>>();
            var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken);
            response.Value = page.Map(item => new InvoiceLineListItemDto
                {
                    Id = item.Id,
                    LineItem = item.LineItem,
                    Price = item.Price,
                    Unit = item.Unit,
                    Quantity = item.Quantity,
                    Total = item.Total,
                    BookingId = item.BookingId,
                    RegistrationNo = item.Booking.Car.RegistrationNo
                });

            return response;
        }
    }
}

