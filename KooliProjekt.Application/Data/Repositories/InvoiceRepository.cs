namespace KooliProjekt.Application.Data.Repositories;

public sealed class InvoiceRepository(ApplicationDbContext dbContext) : BaseRepository<Invoice>(dbContext)
{
}
