using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public record RentCarCommand(int CarId, DateTime Until, decimal StartKm)
    : IRequest<OperationResult<int>>,
        ITransactional
{
    IsolationLevel ITransactional.IsolationLevel => IsolationLevel.Serializable;
}

public sealed class RentCarHandler(
    ApplicationDbContext db,
    IUserProvider user,
    IUnitOfWork unitOfWork
) : IRequestHandler<RentCarCommand, OperationResult<int>>
{
    private int UserId => user.UserId() ?? 0;

    public async Task<OperationResult<int>> Handle(
        RentCarCommand request,
        CancellationToken cancellationToken
    )
    {
        var result = new OperationResult<int>();
        var now = DateTime.UtcNow;
        if (
            request.Until <= now
            || request.StartKm < 0
            || request.StartKm > 99999999.99m
            || decimal.Round(request.StartKm, 2) != request.StartKm
        )
            return result.AddError("Kontrolli lõppaega ja algset läbisõitu.");
        if (!await db.Users.AnyAsync(account => account.Id == UserId, cancellationToken))
            return result.AddError("Kasutajat ei leitud.");
        var car = await db
            .Cars.Include(c => c.CarModel)
            .FirstOrDefaultAsync(c => c.Id == request.CarId, cancellationToken);
        if (car == null)
            return result.AddError("Autot ei leitud.");
        if (
            await db.Bookings.AnyAsync(
                booking =>
                    (
                        booking.IsActive
                        || (booking.Started < request.Until && booking.Finished > now)
                    ) && (booking.CarId == request.CarId || booking.UserId == UserId),
                cancellationToken
            )
        )
            return result.AddError("Auto või kasutaja on sel ajal juba rendiga seotud.");
        var booking = new Booking
        {
            CarId = car.Id,
            UserId = UserId,
            Started = now,
            Finished = request.Until,
            IsActive = true,
            StartKm = request.StartKm,
            FinishKm = request.StartKm,
            KmRate = car.CarModel.KmRate,
            HourlyRate = car.CarModel.HourlyRate,
        };
        await unitOfWork.BookingRepository.AddAsync(booking, cancellationToken);
        result.Value = booking.Id;
        return result;
    }
}
