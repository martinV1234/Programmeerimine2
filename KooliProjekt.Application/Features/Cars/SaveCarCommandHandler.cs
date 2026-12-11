using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

using System.Linq;

namespace KooliProjekt.Application.Features.Cars
{
    public class SaveCarCommandHandler : IRequestHandler<SaveCarCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveCarCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(SaveCarCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            if (!await _unitOfWork.CarModels.AnyAsync(item => item.Id == request.CarModelId, cancellationToken))
            {
                return result.AddPropertyError("CarModelId", "Cannot find related record with ID " + request.CarModelId);
            }
            var entity = new Car();
            if (request.Id == 0)
            {
                _unitOfWork.Cars.Add(entity);
            }
            else
            {
                entity = await _unitOfWork.Cars.GetByIdAsync(request.Id, cancellationToken);
                if (entity == null)
                {
                    return result.AddPropertyError("Id", "Cannot find record with ID " + request.Id);
                }
            }
            entity.RegistrationNo = request.RegistrationNo;
            entity.CarModelId = request.CarModelId;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}
