using TaskCSharp.Modules.Tasks.Application.SearchTasks;
using TaskCSharp.Tests.TestCase;

namespace TaskCSharp.Tests.Modules.Tasks.Infrastructure.Controllers.SearchTasksByUserGraphQlController.Mothers;

public static class SearchTasksByUserGraphQlControllerMother
{
    public static SearchTasksService GetControllerInstance() =>
        Bootstrap.GetRequiredService<SearchTasksService>();
}
