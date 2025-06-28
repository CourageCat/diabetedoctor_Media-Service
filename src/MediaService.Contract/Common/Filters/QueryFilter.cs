namespace MediaService.Contract.Common.Filters;

public class QueryFilter
{
    public string? Cursor { get; set; }
    public int? PageSize { get; set; }
    public string? SortType { get; set; }
    public bool? IsSortAsc { get; set; }
}