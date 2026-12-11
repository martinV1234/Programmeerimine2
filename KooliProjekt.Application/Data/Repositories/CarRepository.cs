using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public sealed class CarRepository(ApplicationDbContext dbContext) : BaseRepository<Car>(dbContext)
{
    public override Task<Car> GetByIdAsync(int id, CancellationToken cancellationToken)
        => Query().Include(car => car.CarModel)
            .SingleOrDefaultAsync(car => car.Id == id, cancellationToken);
}
