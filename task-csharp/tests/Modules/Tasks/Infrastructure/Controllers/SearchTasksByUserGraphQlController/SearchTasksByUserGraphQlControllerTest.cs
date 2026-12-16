using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Tasks.Application.SearchTasks;
using TaskCSharp.Modules.Tasks.Domain.Enums;
using TaskCSharp.Modules.Tasks.Domain.Exceptions;
using TaskCSharp.Modules.Users.Application.AuthenticateUser;
using TaskCSharp.Tests.Modules.Shared.Infrastructure.Repositories;
using TaskCSharp.Tests.Modules.Tasks.Infrastructure.Controllers.SearchTasksByUserGraphQlController.Mothers;
using TaskCSharp.Tests.TestCase;
using Xunit;

namespace TaskCSharp.Tests.Modules.Tasks.Infrastructure.Controllers.SearchTasksByUserGraphQlController;

public sealed class SearchTasksByUserGraphQlControllerTest : AbstractTestCase
{
    static SearchTasksByUserGraphQlControllerTest()
    {
        Bootstrap.RunWithTestDb("search-tasks-by-user");
    }

    [Fact]
    public void TestOkAsSuccessByOwnUserUuid()
    {
        var auth = GetAuthenticatedUser();
        var taskPage = SearchTasksByUserGraphQlControllerMother.GetControllerInstance().Invoke(
            SearchTasksDto.FromPrimitives(Primitives.Of(
                "authUserId", auth.UserId,
                "authUserUuid", UsersRawRepositoryMock.USER_UUID_OK,
                "userUuid", UsersRawRepositoryMock.USER_UUID_OK))).ToPrimitives();
        AssertContains(TasksRawRepositoryMock.TASK_UUID_OK, GetTaskUuids(taskPage));
    }

    [Fact]
    public void TestNokAsNotFoundByOtherUserUuid()
    {
        var auth = GetAuthenticatedUser();
        var exception = Assert.Throws<TasksException.UserNotFound>(() =>
            SearchTasksByUserGraphQlControllerMother.GetControllerInstance().Invoke(
                SearchTasksDto.FromPrimitives(Primitives.Of(
                    "authUserId", auth.UserId,
                    "authUserUuid", UsersRawRepositoryMock.USER_UUID_OK,
                    "userUuid", UsersRawRepositoryMock.USER_UUID_TO_UPDATE))));
        AssertEquals(GraphQlErrorCodeEnum.CODE_USER_NOT_FOUND, exception.Code);
    }

    private static AuthenticateUserResultDto GetAuthenticatedUser() =>
        Bootstrap.GetRequiredService<AuthenticateUserService>().Invoke(
            AuthenticateUserDto.FromPrimitives(Primitives.Of("apiToken", UsersRawRepositoryMock.USER_API_TOKEN_OK)));

    private static List<object?> GetTaskUuids(IDictionary<string, object?> taskPage)
    {
        var taskUuids = new List<object?>();
        var items = taskPage.TryGetValue(TasksKeyEnum.ITEMS, out var rawItems) ? rawItems : null;
        foreach (var item in Primitives.GetPrimitivesList(items))
            taskUuids.Add(item.TryGetValue(TasksKeyEnum.TASK_UUID, out var taskUuid) ? taskUuid : null);
        return taskUuids;
    }
}
