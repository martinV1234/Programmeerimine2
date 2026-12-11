using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Users
{
    public class ListUsersQueryHandler : IRequestHandler<ListUsersQuery, OperationResult<PagedResult<UserListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListUsersQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<UserListItemDto>>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<UserListItemDto>>();
            var query = _dbContext.Users.AsNoTracking();

            var name = request.Name?.Trim();
            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(item => item.Name.Contains(name));
            }

            var email = request.Email?.Trim();
            if (!string.IsNullOrEmpty(email))
            {
                query = query.Where(item => item.Email.Contains(email));
            }

            if (request.IsAdmin is { } isAdmin)
            {
                query = query.Where(item => item.IsAdmin == isAdmin);
            }

            response.Value = await query
                .OrderBy(item => item.Id)
                .Select(item => new UserListItemDto
                {
                    Id = item.Id,
                    Name = item.Name
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return response;
        }
    }
}

