using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Cars
{
    public class GetCarQueryHandler : IRequestHandler<GetCarQuery, OperationResult<CarDto>>
    {
        private readonly CarRepository _repository;

        public GetCarQueryHandler(CarRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<CarDto>> Handle(GetCarQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<CarDto>();
            var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
            response.Value = item == null ? null : new CarDto
                {
                    Id = item.Id,
                    RegistrationNo = item.RegistrationNo,
                    ManufacturerName = item.CarModel.CarManufacturer.Name,
                    ModelName = item.CarModel.Name,
                    CarModelId = item.CarModelId,
                    KmRate = item.CarModel.KmRate,
                    HourlyRate = item.CarModel.HourlyRate
                };

            return response;
        }
    }
}

