using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Tasks.Domain.Enums;

namespace TaskCSharp.Modules.Tasks.Application.SearchTasks;

public sealed class SearchTasksResultDto
{
    public IReadOnlyList<IDictionary<string, object?>> Items { get; private set; } = Array.Empty<IDictionary<string, object?>>();
    public int Page { get; private set; }
    public int PageSize { get; private set; }
    public long TotalItems { get; private set; }
    public int TotalPages { get; private set; }

    private SearchTasksResultDto() { }

    public static SearchTasksResultDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var resultDto = new SearchTasksResultDto();
        if (primitives.TryGetValue(TasksKeyEnum.ITEMS, out var items) &&
            items is IEnumerable<IDictionary<string, object?>> itemList)
        {
            resultDto.Items = new List<IDictionary<string, object?>>(itemList);
        }
        resultDto.Page = Primitives.GetInt(
            primitives.TryGetValue(TasksKeyEnum.PAGE, out var pageValue) ? pageValue : null);
        resultDto.PageSize = Primitives.GetInt(
            primitives.TryGetValue(TasksKeyEnum.PAGE_SIZE, out var pageSizeValue) ? pageSizeValue : null);
        resultDto.TotalItems = Primitives.GetLong(
            primitives.TryGetValue(TasksKeyEnum.TOTAL_ITEMS, out var totalItemsValue) ? totalItemsValue : null);
        resultDto.TotalPages = Primitives.GetInt(
            primitives.TryGetValue(TasksKeyEnum.TOTAL_PAGES, out var totalPagesValue) ? totalPagesValue : null);
        return resultDto;
    }

    public IDictionary<string, object?> ToPrimitives() => new Dictionary<string, object?>
    {
        [TasksKeyEnum.ITEMS] = Items,
        [TasksKeyEnum.PAGE] = Page,
        [TasksKeyEnum.PAGE_SIZE] = PageSize,
        [TasksKeyEnum.TOTAL_ITEMS] = TotalItems,
        [TasksKeyEnum.TOTAL_PAGES] = TotalPages
    };
}
