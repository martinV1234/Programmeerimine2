using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _dbContext;

    public UnitOfWork(
        ApplicationDbContext dbContext,
        UserRepository users,
        CarRepository cars,
        IBookingRepository bookings,
        InvoiceRepository invoices,
        InvoiceLineRepository invoiceLines,
        CarModelRepository carModels,
        CarManufacturerRepository carManufacturers)
    {
        _dbContext = dbContext;
        Users = users;
        Cars = cars;
        Bookings = bookings;
        Invoices = invoices;
        InvoiceLines = invoiceLines;
        CarModels = carModels;
        CarManufacturers = carManufacturers;
    }

    public UserRepository Users { get; }
    public CarRepository Cars { get; }
    public IBookingRepository Bookings { get; }
    public InvoiceRepository Invoices { get; }
    public InvoiceLineRepository InvoiceLines { get; }
    public CarModelRepository CarModels { get; }
    public CarManufacturerRepository CarManufacturers { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        => _dbContext.SaveChangesAsync(cancellationToken);

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken, IsolationLevel? isolationLevel = null)
        => isolationLevel.HasValue
            ? _dbContext.Database.BeginTransactionAsync(isolationLevel.Value, cancellationToken)
            : _dbContext.Database.BeginTransactionAsync(cancellationToken);
}
