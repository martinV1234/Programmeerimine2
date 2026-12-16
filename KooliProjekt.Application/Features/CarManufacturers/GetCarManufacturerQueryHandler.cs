using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.CarManufacturers
{
    public class GetCarManufacturerQueryHandler : IRequestHandler<GetCarManufacturerQuery, OperationResult<CarManufacturerDto>>
    {
        private readonly CarManufacturerRepository _repository;

        public GetCarManufacturerQueryHandler(CarManufacturerRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<CarManufacturerDto>> Handle(GetCarManufacturerQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<CarManufacturerDto>();
            var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
            response.Value = item == null ? null : new CarManufacturerDto
                {
                    Id = item.Id,
                    Name = item.Name,
                    Models = item.CarModels.OrderBy(model => model.Id).Select(model => new CarModelListItemDto { Id = model.Id, Name = model.Name, ManufacturerName = model.CarManufacturer.Name, KmRate = model.KmRate, HourlyRate = model.HourlyRate }).ToList()
                };

            return response;
        }
    }
}

