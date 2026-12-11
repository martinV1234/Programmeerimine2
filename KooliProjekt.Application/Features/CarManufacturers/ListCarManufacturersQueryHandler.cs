using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.CarManufacturers
{
    public class ListCarManufacturersQueryHandler : IRequestHandler<ListCarManufacturersQuery, OperationResult<PagedResult<CarManufacturerListItemDto>>>
    {
        private readonly CarManufacturerRepository _repository;

        public ListCarManufacturersQueryHandler(CarManufacturerRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<PagedResult<CarManufacturerListItemDto>>> Handle(ListCarManufacturersQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<CarManufacturerListItemDto>>();
            response.Value = await _repository.ListAsync(request.Page, request.PageSize, item => new CarManufacturerListItemDto
                {
                    Id = item.Id,
                    Name = item.Name
                }, cancellationToken);

            return response;
        }
    }
}

