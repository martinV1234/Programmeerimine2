namespace KooliProjekt.Application.Data.Repositories;

public sealed class InvoiceLineRepository(ApplicationDbContext dbContext) : BaseRepository<InvoiceLine>(dbContext)
{
}
