using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public;

public record CancelMyBookingCommand(int Id) : IRequest<OperationResult>, ITransactional
{
    IsolationLevel ITransactional.IsolationLevel => IsolationLevel.Serializable;
}

public sealed class CancelMyBookingHandler(IUserProvider user, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelMyBookingCommand, OperationResult>
{
    private int UserId => user.UserId() ?? 0;

    public async Task<OperationResult> Handle(
        CancelMyBookingCommand command,
        CancellationToken cancellationToken
    )
    {
        var result = new OperationResult();
        var cancelled = await unitOfWork.BookingRepository.CancelUpcomingAsync(
            command.Id,
            UserId,
            DateTime.UtcNow,
            cancellationToken
        );
        if (cancelled == 0)
        {
            result.AddError("Tühistatavat broneeringut ei leitud.");
        }
        return result;
    }
}
