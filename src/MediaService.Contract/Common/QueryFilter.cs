namespace MediaService.Contract.Common;
public class QueryFilter
{
    public int? PageIndex { get; set; }
    public int? PageSize { get; set; }
    public string? SortType { get; set; }
    public bool? IsSortASC { get; set; }
}
