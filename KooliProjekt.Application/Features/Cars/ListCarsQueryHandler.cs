using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Cars
{
    public class ListCarsQueryHandler : IRequestHandler<ListCarsQuery, OperationResult<PagedResult<CarListItemDto>>>
    {
        private readonly CarRepository _repository;

        public ListCarsQueryHandler(CarRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<PagedResult<CarListItemDto>>> Handle(ListCarsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<CarListItemDto>>();
            var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken);
            response.Value = page.Map(item => new CarListItemDto
                {
                    Id = item.Id,
                    RegistrationNo = item.RegistrationNo,
                    ManufacturerName = item.CarModel.CarManufacturer.Name,
                    ModelName = item.CarModel.Name
                });

            return response;
        }
    }
}

