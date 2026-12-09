using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Behaviors
{
    public class TransactionalBehavior<TRequest, TResponse> : 
        IPipelineBehavior<TRequest, TResponse> 
        where TRequest : ITransactional
        where TResponse : OperationResult, new()
    {
        private readonly IUnitOfWork _unitOfWork;

        public TransactionalBehavior(IUnitOfWork unitOfWork) 
        { 
            _unitOfWork = unitOfWork;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync(request.IsolationLevel, cancellationToken);
            var response = await next(cancellationToken);
            if (!response.HasErrors)
            {
                await transaction.CommitAsync(cancellationToken);
            }

            return response;
        }
    }
}