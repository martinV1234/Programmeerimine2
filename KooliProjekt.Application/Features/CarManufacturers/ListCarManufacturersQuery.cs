using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.CarManufacturers
{
    public class ListCarManufacturersQuery : IRequest<OperationResult<PagedResult<CarManufacturerListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string Name { get; set; }
        public bool? HasModels { get; set; }
    }
}

