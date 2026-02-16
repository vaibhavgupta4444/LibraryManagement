namespace LibraryManagement.ViewModels;

public class PaginatedList<T>
{
    public List<T> Items { get; set; } = new();
    public int PageIndex { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
    public int PageSize { get; set; }
    public string? SearchTerm { get; set; }

    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;
    public int PreviousPageIndex => HasPreviousPage ? PageIndex - 1 : 1;
    public int NextPageIndex => HasNextPage ? PageIndex + 1 : TotalPages;

    public PaginatedList(List<T> items, int count, int pageIndex, int pageSize, string? searchTerm = null)
    {
        Items = items;
        PageIndex = pageIndex;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        TotalCount = count;
        PageSize = pageSize;
        SearchTerm = searchTerm;
    }

    public static PaginatedList<T> Create(IQueryable<T> source, int pageIndex, int pageSize, string? searchTerm = null)
    {
        var count = source.Count();
        var items = source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
        return new PaginatedList<T>(items, count, pageIndex, pageSize, searchTerm);
    }

    public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize, string? searchTerm = null)
    {
        var count = source.Count();
        var items = source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
        return new PaginatedList<T>(items, count, pageIndex, pageSize, searchTerm);
    }
}