namespace KooliProjekt.Application.Data.Repositories;

public sealed class BookingRepository(ApplicationDbContext dbContext) : BaseRepository<Booking>(dbContext)
{
}
