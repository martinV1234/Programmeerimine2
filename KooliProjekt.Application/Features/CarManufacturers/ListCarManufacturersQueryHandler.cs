using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.CarManufacturers
{
    public class ListCarManufacturersQueryHandler : IRequestHandler<ListCarManufacturersQuery, OperationResult<PagedResult<CarManufacturerListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListCarManufacturersQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<CarManufacturerListItemDto>>> Handle(ListCarManufacturersQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<CarManufacturerListItemDto>>();
            var query = _dbContext.CarManufacturers.AsNoTracking();

            var name = request.Name?.Trim();
            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(item => item.Name.Contains(name));
            }

            if (request.HasModels is { } hasModels)
            {
                query = query.Where(item => item.CarModels.Any() == hasModels);
            }

            response.Value = await query
                .OrderBy(item => item.Id)
                .Select(item => new CarManufacturerListItemDto
                {
                    Id = item.Id,
                    Name = item.Name
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return response;
        }
    }
}

