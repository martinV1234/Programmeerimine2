using System.Collections.Generic;

namespace KooliProjekt.Application.Infrastructure.Paging
{
    public class PagedResult<T> : PagedResultBase
    {
        public IList<T> Results { get; set; }

        public PagedResult()
        {
            Results = new List<T>();
        }

        public static PagedResult<T> Empty(int pageSize = 10, int page = 1) =>
            new()
            {
                CurrentPage = System.Math.Max(page, 1),
                PageSize = pageSize <= 0 ? 10 : System.Math.Min(pageSize, 100),
            };
    }
}
