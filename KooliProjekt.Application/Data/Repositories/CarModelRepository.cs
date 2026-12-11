namespace KooliProjekt.Application.Data.Repositories;

public sealed class CarModelRepository(ApplicationDbContext dbContext) : BaseRepository<CarModel>(dbContext)
{
}
