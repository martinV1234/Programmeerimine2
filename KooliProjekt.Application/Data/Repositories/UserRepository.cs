using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public sealed class UserRepository(ApplicationDbContext context) : BaseRepository<User>(context)
{
    public Task<User> GetByEmailAsync(string email, CancellationToken ct)
        => Entities.FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<bool> IsEmailAvailableAsync(string email, int exceptId, CancellationToken ct)
        => Entities.AllAsync(u => u.Id == exceptId || u.Email != email, ct);
}
