using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;

namespace KooliProjekt.Application.Data.Repositories;

public interface IUnitOfWork
{
    IBookingRepository BookingRepository { get; }
    Task<IDbContextTransaction> BeginTransactionAsync(IsolationLevel isolationLevel, CancellationToken cancellationToken);
}
