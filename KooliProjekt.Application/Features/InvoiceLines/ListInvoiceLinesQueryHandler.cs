using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.InvoiceLines
{
    public class ListInvoiceLinesQueryHandler : IRequestHandler<ListInvoiceLinesQuery, OperationResult<PagedResult<InvoiceLineListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListInvoiceLinesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<InvoiceLineListItemDto>>> Handle(ListInvoiceLinesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<InvoiceLineListItemDto>>();
            if (request.BookingId <= 0 || request.MinTotal > request.MaxTotal)
            {
                response.Value = PagedResult<InvoiceLineListItemDto>.Empty(request.PageSize, request.Page);
                return response;
            }

            var query = _dbContext.InvoiceLines.AsNoTracking();

            if (request.BookingId is { } bookingId)
            {
                query = query.Where(item => item.BookingId == bookingId);
            }

            var lineItem = request.LineItem?.Trim();
            if (!string.IsNullOrEmpty(lineItem))
            {
                query = query.Where(item => item.LineItem.Contains(lineItem));
            }

            var unit = request.Unit?.Trim();
            if (!string.IsNullOrEmpty(unit))
            {
                query = query.Where(item => item.Unit == unit);
            }

            if (request.MinTotal is { } minTotal)
            {
                query = query.Where(item => item.Total >= minTotal);
            }

            if (request.MaxTotal is { } maxTotal)
            {
                query = query.Where(item => item.Total <= maxTotal);
            }

            response.Value = await query
                .OrderBy(item => item.Id)
                .Select(item => new InvoiceLineListItemDto
                {
                    Id = item.Id,
                    LineItem = item.LineItem,
                    Price = item.Price,
                    Unit = item.Unit,
                    Quantity = item.Quantity,
                    Total = item.Total,
                    BookingId = item.BookingId,
                    RegistrationNo = item.Booking.Car.RegistrationNo
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return response;
        }
    }
}

