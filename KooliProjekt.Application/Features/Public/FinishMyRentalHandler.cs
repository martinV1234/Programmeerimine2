using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public record FinishMyRentalCommand(int Id, decimal FinishKm)
    : IRequest<OperationResult>,
        ITransactional
{
    IsolationLevel ITransactional.IsolationLevel => IsolationLevel.Serializable;
}

public sealed class FinishMyRentalHandler(ApplicationDbContext db, IUserProvider user)
    : IRequestHandler<FinishMyRentalCommand, OperationResult>
{
    private int UserId => user.UserId() ?? 0;

    public async Task<OperationResult> Handle(
        FinishMyRentalCommand request,
        CancellationToken cancellationToken
    )
    {
        var result = new OperationResult();
        var booking = await db.Bookings.FirstOrDefaultAsync(
            x => x.Id == request.Id && x.UserId == UserId,
            cancellationToken
        );
        if (booking == null)
            return result.AddError("Renti ei leitud.");
        var now = DateTime.UtcNow;
        if (!booking.IsActive || booking.Started > now)
            return result.AddError("See rent ei ole käimas.");
        var distance = request.FinishKm - booking.StartKm;
        if (
            distance < 0
            || request.FinishKm > 99999999.99m
            || decimal.Round(request.FinishKm, 2) != request.FinishKm
            || distance > 100000m
        )
            return result.AddError(
                "Kontrolli lõppläbisõitu; see peab olema algsest suurem või võrdne ning läbitud vahemaa kuni 100 000 km."
            );
        // Bill each started hundredth of an hour; both quantities use two decimal places.
        var hours = Math.Max(
            0.01m,
            Math.Ceiling((decimal)(now - booking.Started).TotalHours * 100m) / 100m
        );
        var timeTotal = Math.Round(hours * booking.HourlyRate, 2, MidpointRounding.AwayFromZero);
        var distanceTotal = Math.Round(distance * booking.KmRate, 2, MidpointRounding.AwayFromZero);
        if (hours > 100000m || timeTotal > 1000000m || distanceTotal > 1000000m)
            return result.AddError(
                "Rendi arvestus ületab lubatud piiri. Pöördu administraatori poole."
            );
        booking.Finished = now;
        booking.FinishKm = request.FinishKm;
        booking.IsActive = false;
        var invoice = new Invoice
        {
            UserId = UserId,
            InvoiceDate = now,
            DueDate = now.AddDays(14),
            IsPaid = false,
        };
        invoice.InvoiceLines.Add(
            new InvoiceLine
            {
                BookingId = booking.Id,
                LineItem = "Autorendi aeg",
                Unit = "h",
                Price = booking.HourlyRate,
                Quantity = hours,
                Total = timeTotal,
            }
        );
        if (distance > 0)
            invoice.InvoiceLines.Add(
                new InvoiceLine
                {
                    BookingId = booking.Id,
                    LineItem = "Autorendi läbisõit",
                    Unit = "km",
                    Price = booking.KmRate,
                    Quantity = distance,
                    Total = distanceTotal,
                }
            );
        db.Invoices.Add(invoice);
        await db.SaveChangesAsync(cancellationToken);
        return result;
    }
}
