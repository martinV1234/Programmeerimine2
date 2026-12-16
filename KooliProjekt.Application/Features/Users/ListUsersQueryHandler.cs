using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class ListUsersQueryHandler : IRequestHandler<ListUsersQuery, OperationResult<PagedResult<UserListItemDto>>>
    {
        private readonly UserRepository _repository;

        public ListUsersQueryHandler(UserRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<PagedResult<UserListItemDto>>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<UserListItemDto>>();
            var page = await _repository.ListAsync(request.Page, request.PageSize, cancellationToken);
            response.Value = page.Map(item => new UserListItemDto
                {
                    Id = item.Id,
                    Name = item.Name
                });

            return response;
        }
    }
}

