using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Shared.Domain.Enums;
using TaskCSharp.Modules.Tasks.Domain.Entities;
using TaskCSharp.Modules.Tasks.Domain.Enums;
using TaskCSharp.Tests.Modules.GraphQl.Infrastructure.Controllers.GraphQlController.Mothers;
using TaskCSharp.Tests.Modules.GraphQl.Infrastructure.Repositories;
using TaskCSharp.Tests.Modules.Shared.Infrastructure.Repositories;
using TaskCSharp.Tests.TestCase;
using Xunit;

namespace TaskCSharp.Tests.Modules.GraphQl.Infrastructure.Controllers.GraphQlController;

/// <summary>
/// GraphQL answers 200 also for domain errors: the equivalent HTTP code goes in errors[].extensions.code.
/// Mirrors Java: GraphQlControllerTest
/// </summary>
public sealed class GraphQlControllerTest : AbstractTestCase
{
    static GraphQlControllerTest()
    {
        Bootstrap.RunWithTestDb("graphql");
    }

    [Fact]
    public void TestOkAsSuccessByUsersQuery()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_USERS_QUERY);
        AssertEmpty(response.GetErrors());
        AssertContains(
            UsersRawRepositoryMock.USER_UUID_OK,
            GetFieldValues(Primitives.GetPrimitivesList(response.GetData().TryGetValue("users", out var users) ? users : null), "user_uuid"));
    }

    [Fact]
    public void TestOkAsSuccessByUserWithTasksQuery()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_USER_WITH_TASKS_QUERY);
        AssertEmpty(response.GetErrors());
        var user = Primitives.GetPrimitives(response.GetData().TryGetValue("user", out var userValue) ? userValue : null);
        var taskPage = Primitives.GetPrimitives(user.TryGetValue("tasks", out var tasksValue) ? tasksValue : null);
        AssertContains(
            TasksRawRepositoryMock.TASK_UUID_OK,
            GetFieldValues(Primitives.GetPrimitivesList(taskPage.TryGetValue("items", out var items) ? items : null), "task_uuid"));
    }

    [Fact]
    public void TestOkAsSuccessBySearchWithoutFiltersNewestFirst()
    {
        var taskPage = GetTaskPage(GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_SEARCH_WITHOUT_FILTERS_NEWEST_FIRST);
        AssertEquals(
            new List<string> { TasksRawRepositoryMock.SEARCH_TITLE_GAMMA, TasksRawRepositoryMock.SEARCH_TITLE_BETA, TasksRawRepositoryMock.SEARCH_TITLE_ALPHA },
            GetTaskTitles(taskPage));
        var taskIds = GetFieldValues(Primitives.GetPrimitivesList(taskPage.TryGetValue("items", out var items) ? items : null), "task_id")
            .Select(taskId => Primitives.GetInt(taskId)).ToList();
        var taskIdsDesc = new List<int>(taskIds);
        taskIdsDesc.Sort((a, b) => b.CompareTo(a));
        AssertEquals(taskIdsDesc, taskIds);
        AssertEquals(new List<int> { 1, 20, 3, 1 }, GetInts(taskPage, "page", "page_size", "total_items", "total_pages"));
    }

    [Fact]
    public void TestOkAsSuccessBySearchSecondPage()
    {
        var taskPage = GetTaskPage(GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_SEARCH_SECOND_PAGE);
        AssertEquals(new List<string> { TasksRawRepositoryMock.SEARCH_TITLE_ALPHA }, GetTaskTitles(taskPage));
        AssertEquals(new List<int> { 2, 3, 2 }, GetInts(taskPage, "page", "total_items", "total_pages"));
    }

    [Fact]
    public void TestOkAsSuccessBySearchFilteredByTextAndStatus()
    {
        var taskPage = GetTaskPage(GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_SEARCH_FILTERED_BY_TEXT_AND_STATUS);
        AssertEquals(
            new List<string> { TasksRawRepositoryMock.SEARCH_TITLE_GAMMA, TasksRawRepositoryMock.SEARCH_TITLE_ALPHA },
            GetTaskTitles(taskPage));
        AssertEquals(2, Primitives.GetInt(taskPage.TryGetValue("total_items", out var totalItems) ? totalItems : null));
    }

    [Fact]
    public void TestOkAsSuccessBySearchFilteredByTargetDateRange()
    {
        var taskPage = GetTaskPage(GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_SEARCH_FILTERED_BY_TARGET_DATE_RANGE);
        AssertEquals(new List<string> { TasksRawRepositoryMock.SEARCH_TITLE_ALPHA }, GetTaskTitles(taskPage));
    }

    [Fact]
    public void TestOkAsSuccessBySearchTextWithLikeWildcard()
    {
        var taskPage = GetTaskPage(GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_SEARCH_TEXT_WITH_LIKE_WILDCARD);
        AssertEquals(new List<string> { TasksRawRepositoryMock.SEARCH_TITLE_GAMMA }, GetTaskTitles(taskPage));
    }

    [Fact]
    public void TestNokAsBadRequestByInvalidPagination()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_BAD_REQUEST_BY_INVALID_PAGINATION);
        AssertEquals(ExceptionEnum.CODE_BAD_REQUEST, response.GetFirstErrorCode());
        var errorDetails = response.GetFirstErrorDetails();
        AssertCount(1, errorDetails);
        AssertStringContainsString("page:", errorDetails[0]);
        AssertStringContainsString("page_size:", errorDetails[0]);
    }

    [Fact]
    public void TestOkAsSuccessByTaskQueryWithVariables()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_TASK_QUERY_WITH_VARIABLES);
        AssertEmpty(response.GetErrors());
        AssertEquals(TasksRawRepositoryMock.TASK_TITLE_OK, GetDataField(response, "task").GetValueOrDefault("task_title"));
    }

    [Fact]
    public void TestOkAsSuccessByCreateUserMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_CREATE_USER_MUTATION);
        AssertEmpty(response.GetErrors());
        AssertEquals(
            UsersRawRepositoryMock.USER_EMAIL_NEW_GRAPHQL,
            GetDataField(response, "createUser").GetValueOrDefault("user_email"));
    }

    [Fact]
    public void TestOkAsSuccessByCreateTaskMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_CREATE_TASK_MUTATION);
        AssertEmpty(response.GetErrors());
        var createdTask = GetDataField(response, "createTask");
        AssertEquals(UsersRawRepositoryMock.USER_UUID_OK, createdTask.GetValueOrDefault("user_uuid"));
        AssertStringStartsWith(TaskEntity.TASK_UUID_PREFIX, Primitives.GetTrimmedString(createdTask.GetValueOrDefault("task_uuid")));
        AssertEquals(TaskStatusEnum.DEFAULT, createdTask.GetValueOrDefault("task_status"));
        AssertEquals(TaskTypeEnum.DEFAULT, createdTask.GetValueOrDefault("task_type"));
    }

    [Fact]
    public void TestOkAsSuccessByDeleteTaskMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_DELETE_TASK_MUTATION);
        AssertEmpty(response.GetErrors());
        AssertEquals(1, Primitives.GetInt(GetDataField(response, "deleteTask").GetValueOrDefault("affected")));
    }

    [Fact]
    public void TestOkAsSuccessByCreateUserMutationWithoutToken()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_CREATE_USER_MUTATION_WITHOUT_TOKEN);
        AssertEmpty(response.GetErrors());
        AssertNotEmpty(GetDataField(response, "createUser").GetValueOrDefault("api_token"));
    }

    [Fact]
    public void TestOkAsSuccessByLogInMutationWithoutToken()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_LOG_IN_MUTATION_WITHOUT_TOKEN);
        AssertEmpty(response.GetErrors());
        var loggedInUser = GetDataField(response, "logIn");
        AssertEquals(UsersRawRepositoryMock.USER_UUID_TO_LOG_IN, loggedInUser.GetValueOrDefault("user_uuid"));
        AssertNotEquals(UsersRawRepositoryMock.USER_API_TOKEN_TO_LOG_IN, loggedInUser.GetValueOrDefault("api_token"));
    }

    [Fact]
    public void TestNokAsUnauthorizedByWrongPasswordLogInMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_UNAUTHORIZED_BY_WRONG_PASSWORD_LOG_IN_MUTATION);
        AssertEquals(ExceptionEnum.CODE_UNAUTHORIZED, response.GetFirstErrorCode());
        AssertNull(response.GetData().GetValueOrDefault("logIn"));
    }

    [Fact]
    public void TestNokAsUnauthorizedByMissingToken()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_UNAUTHORIZED_BY_MISSING_TOKEN);
        AssertEquals(ExceptionEnum.CODE_UNAUTHORIZED, response.GetFirstErrorCode());
    }

    [Fact]
    public void TestNokAsNotFoundByTaskOfOtherUser()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_NOT_FOUND_BY_TASK_OF_OTHER_USER);
        AssertEquals(ExceptionEnum.CODE_NOT_FOUND, response.GetFirstErrorCode());
        AssertNull(response.GetData().GetValueOrDefault("task"));
    }

    [Fact]
    public void TestNokAsNotFoundByFakeUserUuid()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_NOT_FOUND_BY_FAKE_USER_UUID);
        AssertEquals(ExceptionEnum.CODE_NOT_FOUND, response.GetFirstErrorCode());
        AssertNull(response.GetData().GetValueOrDefault("user"));
    }

    [Fact]
    public void TestNokAsBadRequestByInvalidEmailMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_BAD_REQUEST_BY_INVALID_EMAIL_MUTATION);
        AssertEquals(ExceptionEnum.CODE_BAD_REQUEST, response.GetFirstErrorCode());
        AssertNotEmpty(response.GetFirstErrorDetails());
    }

    [Fact]
    public void TestNokAsConflictByExistingEmailMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_CONFLICT_BY_EXISTING_EMAIL_MUTATION);
        AssertEquals(ExceptionEnum.CODE_CONFLICT, response.GetFirstErrorCode());
    }

    [Fact]
    public void TestNokAsBadRequestByInvalidTaskStatusMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_BAD_REQUEST_BY_INVALID_TASK_STATUS_MUTATION);
        AssertEquals(ExceptionEnum.CODE_BAD_REQUEST, response.GetFirstErrorCode());
    }

    [Fact]
    public void TestNokAsGraphQlErrorByUnknownField()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_GRAPHQL_ERROR_BY_UNKNOWN_FIELD);
        AssertNotEmpty(response.GetErrors());
        AssertEquals(0, response.GetFirstErrorCode());
    }

    [Fact]
    public void TestOkAsSuccessByUpdateUserMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_UPDATE_USER_MUTATION);
        AssertEmpty(response.GetErrors());
        var updatedUser = GetDataField(response, "updateUser");
        AssertEquals(UsersRawRepositoryMock.USER_NAME_UPDATED, updatedUser.GetValueOrDefault("user_name"));
        AssertEquals(UsersRawRepositoryMock.USER_EMAIL_UPDATED, updatedUser.GetValueOrDefault("user_email"));
    }

    [Fact]
    public void TestOkAsSuccessByDeleteUserMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_DELETE_USER_MUTATION);
        AssertEmpty(response.GetErrors());
        AssertEquals(1, Primitives.GetInt(GetDataField(response, "deleteUser").GetValueOrDefault("affected")));
    }

    [Fact]
    public void TestOkAsSuccessByRegenerateApiTokenMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_REGENERATE_API_TOKEN_MUTATION);
        AssertEmpty(response.GetErrors());
        var newApiToken = GetDataField(response, "regenerateApiToken").GetValueOrDefault("api_token");
        AssertNotEmpty(newApiToken);
        AssertNotEquals(UsersRawRepositoryMock.USER_API_TOKEN_TO_REGENERATE, newApiToken);
    }

    [Fact]
    public void TestOkAsSuccessByUpdateTaskMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_UPDATE_TASK_MUTATION);
        AssertEmpty(response.GetErrors());
        AssertEquals(TaskStatusEnum.DONE, GetDataField(response, "updateTask").GetValueOrDefault("task_status"));
    }

    [Fact]
    public void TestNokAsConflictByExistingUserNameMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_CONFLICT_BY_EXISTING_USER_NAME_MUTATION);
        AssertEquals(ExceptionEnum.CODE_CONFLICT, response.GetFirstErrorCode());
    }

    [Fact]
    public void TestNokAsBadRequestByInvalidUserNameAndShortPasswordMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_BAD_REQUEST_BY_INVALID_USER_NAME_AND_SHORT_PASSWORD_MUTATION);
        AssertEquals(ExceptionEnum.CODE_BAD_REQUEST, response.GetFirstErrorCode());
        var errorDetails = string.Join(" ", response.GetFirstErrorDetails());
        AssertStringContainsString("user_name:", errorDetails);
        AssertStringContainsString("password:", errorDetails);
    }

    [Fact]
    public void TestNokAsBadRequestByEmptyUserNameUpdateUserMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_BAD_REQUEST_BY_EMPTY_USER_NAME_UPDATE_USER_MUTATION);
        AssertEquals(ExceptionEnum.CODE_BAD_REQUEST, response.GetFirstErrorCode());
    }

    [Fact]
    public void TestNokAsConflictByEmailOfOtherUserUpdateUserMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_CONFLICT_BY_EMAIL_OF_OTHER_USER_UPDATE_USER_MUTATION);
        AssertEquals(ExceptionEnum.CODE_CONFLICT, response.GetFirstErrorCode());
    }

    [Fact]
    public void TestNokAsNotFoundByOtherUserUuidUpdateUserMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_NOT_FOUND_BY_OTHER_USER_UUID_UPDATE_USER_MUTATION);
        AssertEquals(ExceptionEnum.CODE_NOT_FOUND, response.GetFirstErrorCode());
        AssertNull(response.GetData().GetValueOrDefault("updateUser"));
    }

    [Fact]
    public void TestNokAsNotFoundByOtherUserUuidRegenerateApiTokenMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_NOT_FOUND_BY_OTHER_USER_UUID_REGENERATE_API_TOKEN_MUTATION);
        AssertEquals(ExceptionEnum.CODE_NOT_FOUND, response.GetFirstErrorCode());
    }

    [Fact]
    public void TestNokAsNotFoundByOtherUserUuid()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_NOT_FOUND_BY_OTHER_USER_UUID);
        AssertEquals(ExceptionEnum.CODE_NOT_FOUND, response.GetFirstErrorCode());
        AssertNull(response.GetData().GetValueOrDefault("user"));
    }

    [Fact]
    public void TestNokAsNotFoundByFakeTaskUuid()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_NOT_FOUND_BY_FAKE_TASK_UUID);
        AssertEquals(ExceptionEnum.CODE_NOT_FOUND, response.GetFirstErrorCode());
        AssertNull(response.GetData().GetValueOrDefault("task"));
    }

    [Fact]
    public void TestNokAsBadRequestByInvalidTargetDateMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_BAD_REQUEST_BY_INVALID_TARGET_DATE_MUTATION);
        AssertEquals(ExceptionEnum.CODE_BAD_REQUEST, response.GetFirstErrorCode());
    }

    [Fact]
    public void TestNokAsBadRequestByInvalidTaskTypeUpdateTaskMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_BAD_REQUEST_BY_INVALID_TASK_TYPE_UPDATE_TASK_MUTATION);
        AssertEquals(ExceptionEnum.CODE_BAD_REQUEST, response.GetFirstErrorCode());
    }

    [Fact]
    public void TestNokAsNotFoundByTaskOfOtherUserUpdateTaskMutation()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_NOT_FOUND_BY_TASK_OF_OTHER_USER_UPDATE_TASK_MUTATION);
        AssertEquals(ExceptionEnum.CODE_NOT_FOUND, response.GetFirstErrorCode());
        AssertNull(response.GetData().GetValueOrDefault("updateTask"));
    }

    [Fact]
    public void TestNokAsUnauthorizedByInvalidToken()
    {
        var response = GetGraphQlResponseByTestCase(GraphQlTestCaseEnum.NOK_AS_UNAUTHORIZED_BY_INVALID_TOKEN);
        AssertEquals(ExceptionEnum.CODE_UNAUTHORIZED, response.GetFirstErrorCode());
    }

    [Fact]
    public void TestNokAsBadRequestByEmptyQuery()
    {
        GraphQlRequestMother.GetInstance().GetRequestByTestCase(GraphQlTestCaseEnum.NOK_AS_BAD_REQUEST_BY_EMPTY_QUERY);
        var httpResponse = GraphQlControllerMother.GetControllerInstance().Invoke();
        AssertEquals(ExceptionEnum.CODE_BAD_REQUEST, httpResponse.StatusCode);
    }

    private GraphQlResponseRepositoryMock GetGraphQlResponseByTestCase(string graphQlTestCaseEnum)
    {
        GraphQlRequestMother.GetInstance().GetRequestByTestCase(graphQlTestCaseEnum);
        var httpResponse = GraphQlControllerMother.GetControllerInstance().Invoke();
        AssertEquals(ExceptionEnum.CODE_OK, httpResponse.StatusCode);
        return GraphQlResponseRepositoryMock.FromBody(httpResponse.Body);
    }

    private Dictionary<string, object?> GetTaskPage(string graphQlTestCaseEnum) =>
        GetDataField(GetGraphQlResponseByTestCase(graphQlTestCaseEnum), "tasks");

    private static Dictionary<string, object?> GetDataField(GraphQlResponseRepositoryMock response, string field) =>
        Primitives.GetPrimitives(response.GetData().TryGetValue(field, out var value) ? value : null);

    private static List<object?> GetTaskTitles(Dictionary<string, object?> taskPage) =>
        GetFieldValues(Primitives.GetPrimitivesList(taskPage.TryGetValue("items", out var items) ? items : null), "task_title");

    private static List<object?> GetFieldValues(List<Dictionary<string, object?>> items, string field)
    {
        var values = new List<object?>();
        foreach (var item in items)
            values.Add(item.GetValueOrDefault(field));
        return values;
    }

    private static List<int> GetInts(Dictionary<string, object?> primitives, params string[] keys)
    {
        var ints = new List<int>();
        foreach (var key in keys)
            ints.Add(Primitives.GetInt(primitives.GetValueOrDefault(key)));
        return ints;
    }
}
