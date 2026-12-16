using System;
using System.Linq;
﻿using System.Collections.Generic;

namespace KooliProjekt.Application.Infrastructure.Paging
{
    public class PagedResult<T> : PagedResultBase
    {
        public IList<T> Results { get; set; }

        public PagedResult<TResult> Map<TResult>(Func<T, TResult> map)
            => new PagedResult<TResult>
            {
                CurrentPage = CurrentPage,
                PageCount = PageCount,
                PageSize = PageSize,
                RowCount = RowCount,
                Results = Results.Select(map).ToList()
            };

        public PagedResult()
        {
            Results = new List<T>();
        }
    }
}