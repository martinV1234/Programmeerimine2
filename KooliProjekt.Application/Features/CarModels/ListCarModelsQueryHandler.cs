using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.CarModels
{
    public class ListCarModelsQueryHandler : IRequestHandler<ListCarModelsQuery, OperationResult<PagedResult<CarModelListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListCarModelsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<CarModelListItemDto>>> Handle(ListCarModelsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<CarModelListItemDto>>();
            if (request.ManufacturerId <= 0 || request.MinHourlyRate > request.MaxHourlyRate)
            {
                response.Value = PagedResult<CarModelListItemDto>.Empty(request.PageSize, request.Page);
                return response;
            }

            var query = _dbContext.CarModels.AsNoTracking();

            var name = request.Name?.Trim();
            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(item => item.Name.Contains(name));
            }

            if (request.ManufacturerId is { } manufacturerId)
            {
                query = query.Where(item => item.CarManufacturerId == manufacturerId);
            }

            if (request.MinHourlyRate is { } minHourlyRate)
            {
                query = query.Where(item => item.HourlyRate >= minHourlyRate);
            }

            if (request.MaxHourlyRate is { } maxHourlyRate)
            {
                query = query.Where(item => item.HourlyRate <= maxHourlyRate);
            }

            if (request.HasCars is { } hasCars)
            {
                query = query.Where(item => item.Cars.Any() == hasCars);
            }

            response.Value = await query
                .OrderBy(item => item.Id)
                .Select(item => new CarModelListItemDto
                {
                    Id = item.Id,
                    Name = item.Name,
                    ManufacturerName = item.CarManufacturer.Name,
                    KmRate = item.KmRate,
                    HourlyRate = item.HourlyRate
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return response;
        }
    }
}

