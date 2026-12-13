using Microsoft.EntityFrameworkCore;

namespace UniversitySystem.ViewModels.Shared;

public class PagedList<T> : IPaged {
    public List<T> Items { get; set; } = [];
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }

    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
    public int FirstItemNumber => TotalCount == 0 ? 0 : (Page - 1) * PageSize + 1;
    public int LastItemNumber => Math.Min(Page * PageSize, TotalCount);

    public static async Task<PagedList<T>> CreateAsync(IQueryable<T> query, int page, int pageSize = 10) {
        if (page < 1) page = 1;
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedList<T> { Items = items, Page = page, PageSize = pageSize, TotalCount = total };
    }

    public PagedList<TOut> Map<TOut>(Func<T, TOut> convert)
        => new() { Items = Items.Select(convert).ToList(), Page = Page, PageSize = PageSize, TotalCount = TotalCount };
}
