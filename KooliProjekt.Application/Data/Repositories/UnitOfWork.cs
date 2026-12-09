using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace KooliProjekt.Application.Data.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _dbContext;

    public UnitOfWork(ApplicationDbContext dbContext, IBookingRepository bookingRepository)
    {
        _dbContext = dbContext;
        BookingRepository = bookingRepository;
    }

    public IBookingRepository BookingRepository { get; }

    public Task<IDbContextTransaction> BeginTransactionAsync(IsolationLevel isolationLevel, CancellationToken cancellationToken)
        => _dbContext.Database.BeginTransactionAsync(isolationLevel, cancellationToken);
}
