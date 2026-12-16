using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Bookings
{
    public class GetBookingQueryHandler : IRequestHandler<GetBookingQuery, OperationResult<BookingDto>>
    {
        private readonly IBookingRepository _repository;

        public GetBookingQueryHandler(IBookingRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<BookingDto>> Handle(GetBookingQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<BookingDto>();
            var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
            response.Value = item == null ? null : new BookingDto
                {
                    Id = item.Id,
                    Started = item.Started,
                    Finished = item.Finished,
                    RegistrationNo = item.Car.RegistrationNo,
                    ManufacturerName = item.Car.CarModel.CarManufacturer.Name,
                    ModelName = item.Car.CarModel.Name,
                    UserName = item.User.Name,
                    CarId = item.CarId,
                    UserId = item.UserId,
                    StartKm = item.StartKm,
                    FinishKm = item.FinishKm,
                    KmRate = item.KmRate,
                    HourlyRate = item.HourlyRate
                };

            return response;
        }
    }
}
