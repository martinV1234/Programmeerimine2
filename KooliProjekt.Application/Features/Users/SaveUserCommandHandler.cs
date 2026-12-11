using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

using System.Linq;
using KooliProjekt.Application.Authentication;

namespace KooliProjekt.Application.Features.Users
{
    public class SaveUserCommandHandler : IRequestHandler<SaveUserCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(SaveUserCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var entity = new User();
            if (request.Id == 0)
            {
                _unitOfWork.Users.Add(entity);
            }
            else
            {
                entity = await _unitOfWork.Users.GetByIdAsync(request.Id, cancellationToken);
                if (entity == null)
                {
                    return result.AddPropertyError("Id", "Cannot find record with ID " + request.Id);
                }
            }
            entity.Name = request.Name;
            entity.Phone = request.Phone;
            entity.Email = request.Email;
            entity.IsAdmin = request.IsAdmin;
            entity.Password = PasswordHelper.Hash(request.Password);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}
