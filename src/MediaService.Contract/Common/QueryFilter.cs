namespace MediaService.Contract.Common;
public class QueryFilter
{
    public string? Cursor { get; set; }
    public int? PageSize { get; set; }
    public string? SortType { get; set; }
    public bool? IsSortASC { get; set; }
}
