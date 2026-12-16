using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.CarModels
{
    public class ListCarModelsQueryHandler : IRequestHandler<ListCarModelsQuery, OperationResult<PagedResult<CarModelListItemDto>>>
    {
        private readonly CarModelRepository _repository;

        public ListCarModelsQueryHandler(CarModelRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<PagedResult<CarModelListItemDto>>> Handle(ListCarModelsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<CarModelListItemDto>>();
            var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken);
            response.Value = page.Map(item => new CarModelListItemDto
                {
                    Id = item.Id,
                    Name = item.Name,
                    ManufacturerName = item.CarManufacturer.Name,
                    KmRate = item.KmRate,
                    HourlyRate = item.HourlyRate
                });

            return response;
        }
    }
}

