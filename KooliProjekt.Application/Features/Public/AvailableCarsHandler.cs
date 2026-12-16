using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public record CarInfo(
    int Id,
    string RegistrationNo,
    string Manufacturer,
    string Model,
    decimal KmRate,
    decimal HourlyRate
);

public record AvailableCarsQuery(DateTime From, DateTime Until)
    : IRequest<OperationResult<List<CarInfo>>>
{
    public string RegistrationNo { get; set; }
    public int? ModelId { get; set; }
    public decimal? MinHourlyRate { get; set; }
    public decimal? MaxHourlyRate { get; set; }
}

public sealed class AvailableCarsHandler(ApplicationDbContext db)
    : IRequestHandler<AvailableCarsQuery, OperationResult<List<CarInfo>>>
{
    public async Task<OperationResult<List<CarInfo>>> Handle(
        AvailableCarsQuery request,
        CancellationToken cancellationToken
    )
    {
        if (
            request.From == default
            || request.Until <= request.From
            || request.From < DateTime.UtcNow.AddMinutes(-1)
        )
            return new OperationResult<List<CarInfo>>().AddError(
                "Vali kehtiv tulevane rendiperiood (UTC)."
            );
        if (request.ModelId <= 0 || request.MinHourlyRate > request.MaxHourlyRate)
            return new(new List<CarInfo>());

        var query = db
            .Cars.AsNoTracking()
            .Where(c =>
                !c.Bookings.Any(booking =>
                    booking.IsActive
                    || (booking.Started < request.Until && booking.Finished > request.From)
                )
            );
        var registrationNo = request.RegistrationNo?.Trim();
        if (!string.IsNullOrEmpty(registrationNo))
            query = query.Where(c => c.RegistrationNo.Contains(registrationNo));
        if (request.ModelId is { } modelId)
            query = query.Where(c => c.CarModelId == modelId);
        if (request.MinHourlyRate is { } minHourlyRate)
            query = query.Where(c => c.CarModel.HourlyRate >= minHourlyRate);
        if (request.MaxHourlyRate is { } maxHourlyRate)
            query = query.Where(c => c.CarModel.HourlyRate <= maxHourlyRate);

        var cars = await query
            .OrderBy(c => c.Id)
            .Select(c => new CarInfo(
                c.Id,
                c.RegistrationNo,
                c.CarModel.CarManufacturer.Name,
                c.CarModel.Name,
                c.CarModel.KmRate,
                c.CarModel.HourlyRate
            ))
            .ToListAsync(cancellationToken);
        return new(cars);
    }
}
