using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data
{
    public static class PagingExtensions
    {
        public static async Task<PagedResult<T>> GetPagedAsync<T>(
            this IQueryable<T> query,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default
        )
        {
            var result = PagedResult<T>.Empty(pageSize, page);
            result.RowCount = await query.CountAsync(cancellationToken);

            var pageCount = (double)result.RowCount / result.PageSize;
            result.PageCount = (int)Math.Ceiling(pageCount);

            // Use long arithmetic so an extreme page number cannot overflow Skip.
            var skip = (long)(result.CurrentPage - 1) * result.PageSize;
            if (skip >= result.RowCount)
            {
                return result;
            }
            result.Results = await query
                .Skip((int)skip)
                .Take(result.PageSize)
                .ToListAsync(cancellationToken);

            return result;
        }
    }
}
