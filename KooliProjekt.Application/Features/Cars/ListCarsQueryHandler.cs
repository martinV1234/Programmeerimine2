using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Cars
{
    public class ListCarsQueryHandler : IRequestHandler<ListCarsQuery, OperationResult<PagedResult<CarListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListCarsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<CarListItemDto>>> Handle(ListCarsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<CarListItemDto>>();
            if (request.ModelId <= 0)
            {
                response.Value = PagedResult<CarListItemDto>.Empty(request.PageSize, request.Page);
                return response;
            }

            var query = _dbContext.Cars.AsNoTracking();

            var registrationNo = request.RegistrationNo?.Trim();
            if (!string.IsNullOrEmpty(registrationNo))
            {
                query = query.Where(item => item.RegistrationNo.Contains(registrationNo));
            }

            if (request.ModelId is { } modelId)
            {
                query = query.Where(item => item.CarModelId == modelId);
            }

            if (request.HasBookings is { } hasBookings)
            {
                query = query.Where(item => item.Bookings.Any() == hasBookings);
            }

            response.Value = await query
                .OrderBy(item => item.Id)
                .Select(item => new CarListItemDto
                {
                    Id = item.Id,
                    RegistrationNo = item.RegistrationNo,
                    ManufacturerName = item.CarModel.CarManufacturer.Name,
                    ModelName = item.CarModel.Name
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return response;
        }
    }
}

