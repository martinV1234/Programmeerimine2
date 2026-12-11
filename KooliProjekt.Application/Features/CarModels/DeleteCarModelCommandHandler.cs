using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.CarModels
{
    public class DeleteCarModelCommandHandler : IRequestHandler<DeleteCarModelCommand, OperationResult>
    {
        private readonly CarModelRepository _repository;

        public DeleteCarModelCommandHandler(CarModelRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(DeleteCarModelCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            await _repository.DeleteAsync(item => item.Id == request.Id, cancellationToken);
            return result;
        }
    }
}
