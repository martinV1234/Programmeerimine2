using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.CarManufacturers
{
    public class DeleteCarManufacturerCommandHandler : IRequestHandler<DeleteCarManufacturerCommand, OperationResult>
    {
        private readonly CarManufacturerRepository _repository;

        public DeleteCarManufacturerCommandHandler(CarManufacturerRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(DeleteCarManufacturerCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            await _repository.DeleteAsync(item => item.Id == request.Id, cancellationToken);
            return result;
        }
    }
}
