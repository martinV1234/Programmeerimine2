using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Invoices
{
    public class ListInvoicesQueryHandler : IRequestHandler<ListInvoicesQuery, OperationResult<PagedResult<InvoiceListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListInvoicesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<InvoiceListItemDto>>> Handle(ListInvoicesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<InvoiceListItemDto>>();
            if (request.UserId <= 0 || request.InvoiceFrom > request.InvoiceTo)
            {
                response.Value = PagedResult<InvoiceListItemDto>.Empty(request.PageSize, request.Page);
                return response;
            }

            var query = _dbContext.Invoices.AsNoTracking();

            if (request.UserId is { } userId)
            {
                query = query.Where(item => item.UserId == userId);
            }

            if (request.InvoiceFrom is { } invoiceFrom)
            {
                query = query.Where(item => item.InvoiceDate >= invoiceFrom);
            }

            if (request.InvoiceTo is { } invoiceTo)
            {
                query = query.Where(item => item.InvoiceDate <= invoiceTo);
            }

            if (request.IsPaid is { } isPaid)
            {
                query = query.Where(item => item.IsPaid == isPaid);
            }

            if (request.HasLines is { } hasLines)
            {
                query = query.Where(item => item.InvoiceLines.Any() == hasLines);
            }

            response.Value = await query
                .OrderBy(item => item.Id)
                .Select(item => new InvoiceListItemDto
                {
                    Id = item.Id,
                    InvoiceDate = item.InvoiceDate,
                    DueDate = item.DueDate,
                    IsPaid = item.IsPaid,
                    UserName = item.User.Name
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return response;
        }
    }
}

