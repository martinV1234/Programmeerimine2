using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
namespace KooliProjekt.Application.Features.Cars
{
    public class ListFilesQueryHandler : IRequestHandler<ListFilesQuery, OperationResult<IReadOnlyList<string>>>
    {
        private readonly IFileClient _files;

        public ListFilesQueryHandler(IFileClient files)
        {
            _files = files;
        }

        public async Task<OperationResult<IReadOnlyList<string>>> Handle(ListFilesQuery request, CancellationToken ct)
        {
            var files = await _files.List(FileStore.Cars + "/" + request.CarId, ct);
            var fileName = request.FileName?.Trim();
            if (!string.IsNullOrEmpty(fileName))
            {
                files = files.Where(name => name.Contains(fileName, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            return new(files);
        }
    }
}
