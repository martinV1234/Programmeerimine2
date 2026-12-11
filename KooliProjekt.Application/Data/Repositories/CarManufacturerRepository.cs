namespace KooliProjekt.Application.Data.Repositories;

public sealed class CarManufacturerRepository(ApplicationDbContext dbContext) : BaseRepository<CarManufacturer>(dbContext)
{
}
