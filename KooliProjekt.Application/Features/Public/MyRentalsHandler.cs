using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public record RentalInfo(
    int Id,
    int CarId,
    string RegistrationNo,
    DateTime Started,
    DateTime Finished,
    bool IsActive,
    decimal StartKm,
    decimal FinishKm,
    decimal KmRate,
    decimal HourlyRate
);

public abstract class RentalFilters
{
    public int? CarId { get; set; }
    public DateTime? StartedFrom { get; set; }
    public DateTime? StartedTo { get; set; }
    public bool? IsActive { get; set; }
}

public sealed class MyRentalsQuery : RentalFilters, IRequest<OperationResult<List<RentalInfo>>> { }

public sealed class PagedMyRentalsQuery
    : RentalFilters,
        IRequest<OperationResult<PagedResult<RentalInfo>>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public record MyRentalQuery(int Id) : IRequest<OperationResult<RentalInfo>>;

public sealed class MyRentalsHandler(ApplicationDbContext db, IUserProvider user)
    : IRequestHandler<MyRentalsQuery, OperationResult<List<RentalInfo>>>,
        IRequestHandler<PagedMyRentalsQuery, OperationResult<PagedResult<RentalInfo>>>,
        IRequestHandler<MyRentalQuery, OperationResult<RentalInfo>>
{
    private int UserId => user.UserId() ?? 0;

    private IQueryable<RentalInfo> Rentals(int? id = null, RentalFilters filter = null)
    {
        var query = db
            .Bookings.AsNoTracking()
            .Where(booking => booking.UserId == UserId && (!id.HasValue || booking.Id == id));
        if (filter != null)
        {
            if (filter.CarId is { } carId)
                query = query.Where(booking => booking.CarId == carId);
            if (filter.StartedFrom is { } startedFrom)
                query = query.Where(booking => booking.Started >= startedFrom);
            if (filter.StartedTo is { } startedTo)
                query = query.Where(booking => booking.Started <= startedTo);
            if (filter.IsActive is { } isActive)
                query = query.Where(booking => booking.IsActive == isActive);
        }
        return query
            .OrderByDescending(booking => booking.Started)
            .ThenByDescending(booking => booking.Id)
            .Select(booking => new RentalInfo(
                booking.Id,
                booking.CarId,
                booking.Car.RegistrationNo,
                booking.Started,
                booking.Finished,
                booking.IsActive,
                booking.StartKm,
                booking.FinishKm,
                booking.KmRate,
                booking.HourlyRate
            ));
    }

    public async Task<OperationResult<List<RentalInfo>>> Handle(
        MyRentalsQuery query,
        CancellationToken cancellationToken
    )
    {
        if (query.CarId <= 0 || query.StartedFrom > query.StartedTo)
            return new(new List<RentalInfo>());
        return new(await Rentals(filter: query).ToListAsync(cancellationToken));
    }

    public async Task<OperationResult<PagedResult<RentalInfo>>> Handle(
        PagedMyRentalsQuery query,
        CancellationToken cancellationToken
    )
    {
        if (query.CarId <= 0 || query.StartedFrom > query.StartedTo)
            return new(PagedResult<RentalInfo>.Empty(query.PageSize, query.Page));

        return new(
            await Rentals(filter: query)
                .GetPagedAsync(query.Page, query.PageSize, cancellationToken)
        );
    }

    public async Task<OperationResult<RentalInfo>> Handle(
        MyRentalQuery request,
        CancellationToken cancellationToken
    ) => new(await Rentals(request.Id).FirstOrDefaultAsync(cancellationToken));
}
