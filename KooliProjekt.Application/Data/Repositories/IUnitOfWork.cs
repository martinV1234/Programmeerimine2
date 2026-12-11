using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;

namespace KooliProjekt.Application.Data.Repositories;

public interface IUnitOfWork
{
    UserRepository Users { get; }
    CarRepository Cars { get; }
    IBookingRepository Bookings { get; }
    InvoiceRepository Invoices { get; }
    InvoiceLineRepository InvoiceLines { get; }
    CarModelRepository CarModels { get; }
    CarManufacturerRepository CarManufacturers { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken, IsolationLevel? isolationLevel = null);
}
