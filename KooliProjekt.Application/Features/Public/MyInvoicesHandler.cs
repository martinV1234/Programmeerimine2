using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public record InvoiceLineInfo(
    int Id,
    string LineItem,
    decimal Price,
    string Unit,
    decimal Quantity,
    decimal Total
);

public record InvoiceInfo(
    int Id,
    DateTime InvoiceDate,
    DateTime DueDate,
    bool IsPaid,
    List<InvoiceLineInfo> Lines
);

public sealed class MyInvoicesQuery : IRequest<OperationResult<List<InvoiceInfo>>>
{
    public DateTime? InvoiceFrom { get; set; }
    public DateTime? InvoiceTo { get; set; }
    public bool? IsPaid { get; set; }
    public bool? HasLines { get; set; }
}

public record MyInvoiceQuery(int Id) : IRequest<OperationResult<InvoiceInfo>>;

public sealed class MyInvoicesHandler(ApplicationDbContext db, IUserProvider user)
    : IRequestHandler<MyInvoicesQuery, OperationResult<List<InvoiceInfo>>>,
        IRequestHandler<MyInvoiceQuery, OperationResult<InvoiceInfo>>
{
    private int UserId => user.UserId() ?? 0;

    private IQueryable<InvoiceInfo> Invoices(int? id = null, MyInvoicesQuery filter = null)
    {
        var userId = UserId;
        var query = db
            .Invoices.AsNoTracking()
            .Where(i => i.UserId == userId && (!id.HasValue || i.Id == id));
        if (filter != null)
        {
            if (filter.InvoiceFrom is { } invoiceFrom)
                query = query.Where(i => i.InvoiceDate >= invoiceFrom);
            if (filter.InvoiceTo is { } invoiceTo)
                query = query.Where(i => i.InvoiceDate <= invoiceTo);
            if (filter.IsPaid is { } isPaid)
                query = query.Where(i => i.IsPaid == isPaid);
            if (filter.HasLines is { } hasLines)
                query = query.Where(i =>
                    i.InvoiceLines.Any(l => l.Booking.UserId == userId) == hasLines
                );
        }
        return query
            .OrderByDescending(i => i.InvoiceDate)
            .Select(i => new InvoiceInfo(
                i.Id,
                i.InvoiceDate,
                i.DueDate,
                i.IsPaid,
                i.InvoiceLines.Where(l => l.Booking.UserId == userId)
                    .Select(l => new InvoiceLineInfo(
                        l.Id,
                        l.LineItem,
                        l.Price,
                        l.Unit,
                        l.Quantity,
                        l.Total
                    ))
                    .ToList()
            ));
    }

    public async Task<OperationResult<List<InvoiceInfo>>> Handle(
        MyInvoicesQuery query,
        CancellationToken cancellationToken
    )
    {
        if (query.InvoiceFrom > query.InvoiceTo)
            return new(new List<InvoiceInfo>());
        return new(await Invoices(filter: query).ToListAsync(cancellationToken));
    }

    public async Task<OperationResult<InvoiceInfo>> Handle(
        MyInvoiceQuery request,
        CancellationToken cancellationToken
    ) => new(await Invoices(request.Id).FirstOrDefaultAsync(cancellationToken));
}
