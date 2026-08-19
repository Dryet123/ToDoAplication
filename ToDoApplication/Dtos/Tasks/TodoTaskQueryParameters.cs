namespace ToDoApplication.Dtos.Tasks;

public class TodoTaskQueryParameters
{
    public const int MaxPageSize = 100;

    private int _page = 1;
    private int _pageSize = 20;

    public int Page
    {
        get => _page;
        set => _page = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value < 1 ? 1 : Math.Min(value, MaxPageSize);
    }

    public string? Search { get; set; }

    public int? CategoryId { get; set; }

    public bool? IsCompleted { get; set; }
}
