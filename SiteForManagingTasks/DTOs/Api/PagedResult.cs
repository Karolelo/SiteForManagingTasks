namespace SiteForManagingTasks.DTOs.Api;

public class PagedResult<T>
{
    public List<T> Items { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public bool HasNextPage => Page < TotalPages - 1;
    public bool HasPreviousPage => Page > 0;

    public static PagedResult<T> Create(IEnumerable<T> allItems, int page, int pageSize)
    {
        if (page < 0)
            throw new ArgumentOutOfRangeException(nameof(page), "Page cannot be negative.");

        var itemsList = allItems.ToList();
        int totalCount = itemsList.Count;
        int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        if (totalCount > 0 && page >= totalPages)
            throw new ArgumentOutOfRangeException(nameof(page),
                $"Page {page} is out of range. Total pages: {totalPages}.");

        var items = itemsList
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<T>
        {
            Items      = items,
            Page       = page,
            PageSize   = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }
}