namespace KooliProjekt.Application.Data.Repositories;

public sealed class UserRepository(ApplicationDbContext dbContext) : BaseRepository<User>(dbContext)
{
}
