using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Cars
{
    public class GetFileCommand : IRequest<OperationResult<byte[]>>
    {
        public int CarId { get; set; }
        public string FileName { get; set; }
    }
}
