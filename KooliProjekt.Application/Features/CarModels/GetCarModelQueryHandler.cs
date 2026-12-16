using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.CarModels
{
    public class GetCarModelQueryHandler : IRequestHandler<GetCarModelQuery, OperationResult<CarModelDto>>
    {
        private readonly CarModelRepository _repository;

        public GetCarModelQueryHandler(CarModelRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<CarModelDto>> Handle(GetCarModelQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<CarModelDto>();
            var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
            response.Value = item == null ? null : new CarModelDto
                {
                    Id = item.Id,
                    Name = item.Name,
                    ManufacturerName = item.CarManufacturer.Name,
                    KmRate = item.KmRate,
                    HourlyRate = item.HourlyRate,
                    CarManufacturerId = item.CarManufacturerId,
                    CarCount = item.Cars.Count
                };

            return response;
        }
    }
}

