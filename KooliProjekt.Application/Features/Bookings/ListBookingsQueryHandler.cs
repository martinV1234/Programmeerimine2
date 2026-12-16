using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Bookings
{
    public class ListBookingsQueryHandler : IRequestHandler<ListBookingsQuery, OperationResult<PagedResult<BookingListItemDto>>>
    {
        private readonly IBookingRepository _repository;

        public ListBookingsQueryHandler(IBookingRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<PagedResult<BookingListItemDto>>> Handle(ListBookingsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<BookingListItemDto>>();
            var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken);
            response.Value = page.Map(item => new BookingListItemDto
                {
                    Id = item.Id,
                    Started = item.Started,
                    Finished = item.Finished,
                    RegistrationNo = item.Car.RegistrationNo,
                    ManufacturerName = item.Car.CarModel.CarManufacturer.Name,
                    ModelName = item.Car.CarModel.Name,
                    UserName = item.User.Name
                });

            return response;
        }
    }
}

