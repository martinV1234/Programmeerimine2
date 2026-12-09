using System.Linq;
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
        private readonly IBookingRepository _bookingRepository;

        public ListBookingsQueryHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<OperationResult<PagedResult<BookingListItemDto>>> Handle(ListBookingsQuery request, CancellationToken cancellationToken)
        {
            var page = await _bookingRepository.ListAsync(request.Page, request.PageSize, cancellationToken);
            return new OperationResult<PagedResult<BookingListItemDto>>(new PagedResult<BookingListItemDto>
            {
                CurrentPage = page.CurrentPage,
                PageSize = page.PageSize,
                PageCount = page.PageCount,
                RowCount = page.RowCount,
                Results = page.Results.Select(item => new BookingListItemDto
                {
                    Id = item.Id,
                    Started = item.Started,
                    Finished = item.Finished,
                    RegistrationNo = item.Car.RegistrationNo,
                    ManufacturerName = item.Car.CarModel.CarManufacturer.Name,
                    ModelName = item.Car.CarModel.Name,
                    UserName = item.User.Name
                }).ToList()
            });
        }
    }
}

