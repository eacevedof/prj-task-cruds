using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Tasks.Domain.Enums;
using TaskCSharp.Tests.Modules.Shared.Infrastructure.Components;
using TaskCSharp.Tests.Modules.Shared.Infrastructure.Repositories;

namespace TaskCSharp.Tests.Modules.GraphQl.Infrastructure.Controllers.GraphQlController.Mothers;

public sealed class GraphQlRequestMother
{
    private const string MUTATION_CREATE_USER = "mutation($userName: String!, $userEmail: String!, $password: String!) { createUser(user_name: $userName, user_email: $userEmail, password: $password) { user_uuid } }";
    private const string MUTATION_UPDATE_USER = "mutation($userUuid: ID!, $userName: String!, $userEmail: String!) { updateUser(user_uuid: $userUuid, user_name: $userName, user_email: $userEmail) { user_uuid user_name user_email } }";
    private const string MUTATION_REGENERATE_API_TOKEN = "mutation($userUuid: ID!) { regenerateApiToken(user_uuid: $userUuid) { user_uuid api_token } }";
    private const string MUTATION_UPDATE_TASK = "mutation($taskUuid: ID!, $taskTitle: String!, $taskStatus: String, $taskType: String) { updateTask(task_uuid: $taskUuid, task_title: $taskTitle, task_status: $taskStatus, task_type: $taskType) { task_uuid task_title task_status } }";

    public static GraphQlRequestMother GetInstance() => new();

    public Dictionary<string, string> GetRequestByTestCase(string useCase)
    {
        var userUuidOk = UsersRawRepositoryMock.USER_UUID_OK;
        return useCase switch
        {
            GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_USERS_QUERY =>
                GetGraphQlRequest("{ users { user_uuid user_name user_email } }"),
            GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_USER_WITH_TASKS_QUERY =>
                GetGraphQlRequest("{ user(user_uuid: \"" + userUuidOk + "\") { user_uuid tasks { items { task_uuid task_title } total_items } } }"),
            GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_SEARCH_WITHOUT_FILTERS_NEWEST_FIRST =>
                GetSearchRequest("{ tasks { items { task_id task_title } page page_size total_items total_pages } }"),
            GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_SEARCH_SECOND_PAGE =>
                GetSearchRequest("{ tasks(page: 2, page_size: 2) { items { task_title } page total_items total_pages } }"),
            GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_SEARCH_FILTERED_BY_TEXT_AND_STATUS =>
                GetSearchRequest(
                    "query($filter: TasksFilter) { tasks(filter: $filter) { items { task_title } total_items } }",
                    Primitives.Of("filter", Primitives.Of("task_text", "SEARCH", "task_status", TaskStatusEnum.PENDING))),
            GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_SEARCH_FILTERED_BY_TARGET_DATE_RANGE =>
                GetSearchRequest(
                    "query($filter: TasksFilter) { tasks(filter: $filter) { items { task_title } total_items } }",
                    Primitives.Of("filter", Primitives.Of("target_date_from", "2026-01-01", "target_date_to", "2026-04-01"))),
            GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_SEARCH_TEXT_WITH_LIKE_WILDCARD =>
                GetSearchRequest("{ tasks(filter: {task_text: \"%\"}) { items { task_title } total_items } }"),
            GraphQlTestCaseEnum.NOK_AS_BAD_REQUEST_BY_INVALID_PAGINATION =>
                GetSearchRequest("{ tasks(page: 0, page_size: 101) { total_items } }"),
            GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_TASK_QUERY_WITH_VARIABLES =>
                GetGraphQlRequest(
                    "query GetTask($taskUuid: ID!) { task(task_uuid: $taskUuid) { task_uuid task_title } }",
                    Primitives.Of("taskUuid", TasksRawRepositoryMock.TASK_UUID_OK)),
            GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_CREATE_USER_MUTATION =>
                GetGraphQlRequest(
                    "mutation($userName: String!, $userEmail: String!, $password: String!) { createUser(user_name: $userName, user_email: $userEmail, password: $password) { user_uuid user_email } }",
                    Primitives.Of(
                        "userName", UsersRawRepositoryMock.USER_NAME_NEW_GRAPHQL,
                        "userEmail", UsersRawRepositoryMock.USER_EMAIL_NEW_GRAPHQL,
                        "password", UsersRawRepositoryMock.USER_PASSWORD_NEW)),
            GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_CREATE_TASK_MUTATION =>
                GetGraphQlRequest("mutation { createTask(task_title: \"Task GraphQL\") { task_uuid user_uuid task_status task_type } }"),
            GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_DELETE_TASK_MUTATION =>
                GetGraphQlRequest(
                    "mutation($taskUuid: ID!) { deleteTask(task_uuid: $taskUuid) { task_uuid affected } }",
                    Primitives.Of("taskUuid", TasksRawRepositoryMock.TASK_UUID_TO_DELETE_GRAPHQL)),
            GraphQlTestCaseEnum.NOK_AS_NOT_FOUND_BY_FAKE_USER_UUID =>
                GetGraphQlRequest(
                    "query($userUuid: ID!) { user(user_uuid: $userUuid) { user_uuid } }",
                    Primitives.Of("userUuid", UsersRawRepositoryMock.USER_UUID_NOK)),
            GraphQlTestCaseEnum.NOK_AS_BAD_REQUEST_BY_INVALID_EMAIL_MUTATION =>
                GetGraphQlRequest(
                    MUTATION_CREATE_USER,
                    Primitives.Of(
                        "userName", UsersRawRepositoryMock.USER_NAME_OTHER,
                        "userEmail", UsersRawRepositoryMock.USER_EMAIL_INVALID,
                        "password", UsersRawRepositoryMock.USER_PASSWORD_NEW)),
            GraphQlTestCaseEnum.NOK_AS_CONFLICT_BY_EXISTING_EMAIL_MUTATION =>
                GetGraphQlRequest(
                    MUTATION_CREATE_USER,
                    Primitives.Of(
                        "userName", UsersRawRepositoryMock.USER_NAME_OTHER,
                        "userEmail", UsersRawRepositoryMock.USER_EMAIL_OK,
                        "password", UsersRawRepositoryMock.USER_PASSWORD_NEW)),
            GraphQlTestCaseEnum.NOK_AS_BAD_REQUEST_BY_INVALID_TASK_STATUS_MUTATION =>
                GetGraphQlRequest(
                    "mutation($taskStatus: String) { createTask(task_title: \"Task GraphQL\", task_status: $taskStatus) { task_uuid } }",
                    Primitives.Of("taskStatus", TasksRawRepositoryMock.TASK_STATUS_INVALID)),
            GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_CREATE_USER_MUTATION_WITHOUT_TOKEN =>
                GetGraphQlRequest(
                    "mutation($userName: String!, $userEmail: String!, $password: String!) { createUser(user_name: $userName, user_email: $userEmail, password: $password) { user_uuid api_token } }",
                    Primitives.Of(
                        "userName", UsersRawRepositoryMock.USER_NAME_NEW_GRAPHQL_WITHOUT_TOKEN,
                        "userEmail", UsersRawRepositoryMock.USER_EMAIL_NEW_GRAPHQL_WITHOUT_TOKEN,
                        "password", UsersRawRepositoryMock.USER_PASSWORD_NEW),
                    ""),
            GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_LOG_IN_MUTATION_WITHOUT_TOKEN =>
                GetGraphQlRequest(
                    "mutation($userName: String!, $password: String!) { logIn(user_name: $userName, password: $password) { user_uuid api_token } }",
                    Primitives.Of(
                        "userName", UsersRawRepositoryMock.USER_NAME_TO_LOG_IN,
                        "password", UsersRawRepositoryMock.USER_PASSWORD_TO_LOG_IN),
                    ""),
            GraphQlTestCaseEnum.NOK_AS_UNAUTHORIZED_BY_WRONG_PASSWORD_LOG_IN_MUTATION =>
                GetGraphQlRequest(
                    "mutation($userName: String!, $password: String!) { logIn(user_name: $userName, password: $password) { user_uuid } }",
                    Primitives.Of(
                        "userName", UsersRawRepositoryMock.USER_NAME_TO_LOG_IN,
                        "password", UsersRawRepositoryMock.USER_PASSWORD_NOK),
                    ""),
            GraphQlTestCaseEnum.NOK_AS_UNAUTHORIZED_BY_MISSING_TOKEN =>
                GetGraphQlRequest("{ users { user_uuid } }", Primitives.Of(), ""),
            GraphQlTestCaseEnum.NOK_AS_NOT_FOUND_BY_TASK_OF_OTHER_USER =>
                GetGraphQlRequest(
                    "query($taskUuid: ID!) { task(task_uuid: $taskUuid) { task_uuid } }",
                    Primitives.Of("taskUuid", TasksRawRepositoryMock.TASK_UUID_OK),
                    UsersRawRepositoryMock.USER_API_TOKEN_TO_UPDATE),
            GraphQlTestCaseEnum.NOK_AS_GRAPHQL_ERROR_BY_UNKNOWN_FIELD =>
                GetGraphQlRequest("{ users { unknown_field } }"),
            GraphQlTestCaseEnum.NOK_AS_BAD_REQUEST_BY_EMPTY_QUERY =>
                GetGraphQlRequest("   "),
            GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_UPDATE_USER_MUTATION =>
                GetGraphQlRequest(
                    MUTATION_UPDATE_USER,
                    Primitives.Of(
                        "userUuid", UsersRawRepositoryMock.USER_UUID_TO_UPDATE,
                        "userName", UsersRawRepositoryMock.USER_NAME_UPDATED,
                        "userEmail", UsersRawRepositoryMock.USER_EMAIL_UPDATED),
                    UsersRawRepositoryMock.USER_API_TOKEN_TO_UPDATE),
            GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_DELETE_USER_MUTATION =>
                GetGraphQlRequest(
                    "mutation($userUuid: ID!) { deleteUser(user_uuid: $userUuid) { user_uuid affected } }",
                    Primitives.Of("userUuid", UsersRawRepositoryMock.USER_UUID_TO_DELETE),
                    UsersRawRepositoryMock.USER_API_TOKEN_TO_DELETE),
            GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_REGENERATE_API_TOKEN_MUTATION =>
                GetGraphQlRequest(
                    MUTATION_REGENERATE_API_TOKEN,
                    Primitives.Of("userUuid", UsersRawRepositoryMock.USER_UUID_TO_REGENERATE),
                    UsersRawRepositoryMock.USER_API_TOKEN_TO_REGENERATE),
            GraphQlTestCaseEnum.OK_AS_SUCCESS_BY_UPDATE_TASK_MUTATION =>
                GetGraphQlRequest(
                    MUTATION_UPDATE_TASK,
                    Primitives.Of(
                        "taskUuid", TasksRawRepositoryMock.TASK_UUID_TO_UPDATE,
                        "taskTitle", "Task actualizada",
                        "taskStatus", TaskStatusEnum.DONE)),
            GraphQlTestCaseEnum.NOK_AS_CONFLICT_BY_EXISTING_USER_NAME_MUTATION =>
                GetGraphQlRequest(
                    MUTATION_CREATE_USER,
                    Primitives.Of(
                        "userName", UsersRawRepositoryMock.USER_NAME_OK,
                        "userEmail", UsersRawRepositoryMock.USER_EMAIL_NEW,
                        "password", UsersRawRepositoryMock.USER_PASSWORD_NEW),
                    ""),
            GraphQlTestCaseEnum.NOK_AS_BAD_REQUEST_BY_INVALID_USER_NAME_AND_SHORT_PASSWORD_MUTATION =>
                GetGraphQlRequest(
                    MUTATION_CREATE_USER,
                    Primitives.Of(
                        "userName", UsersRawRepositoryMock.USER_NAME_INVALID,
                        "userEmail", UsersRawRepositoryMock.USER_EMAIL_NEW,
                        "password", "short"),
                    ""),
            GraphQlTestCaseEnum.NOK_AS_BAD_REQUEST_BY_EMPTY_USER_NAME_UPDATE_USER_MUTATION =>
                GetGraphQlRequest(
                    MUTATION_UPDATE_USER,
                    Primitives.Of(
                        "userUuid", UsersRawRepositoryMock.USER_UUID_TO_UPDATE,
                        "userName", "  ",
                        "userEmail", UsersRawRepositoryMock.USER_EMAIL_UPDATED),
                    UsersRawRepositoryMock.USER_API_TOKEN_TO_UPDATE),
            GraphQlTestCaseEnum.NOK_AS_CONFLICT_BY_EMAIL_OF_OTHER_USER_UPDATE_USER_MUTATION =>
                GetGraphQlRequest(
                    MUTATION_UPDATE_USER,
                    Primitives.Of(
                        "userUuid", UsersRawRepositoryMock.USER_UUID_TO_UPDATE,
                        "userName", UsersRawRepositoryMock.USER_NAME_UPDATED,
                        "userEmail", UsersRawRepositoryMock.USER_EMAIL_OK),
                    UsersRawRepositoryMock.USER_API_TOKEN_TO_UPDATE),
            GraphQlTestCaseEnum.NOK_AS_NOT_FOUND_BY_OTHER_USER_UUID_UPDATE_USER_MUTATION =>
                GetGraphQlRequest(
                    MUTATION_UPDATE_USER,
                    Primitives.Of(
                        "userUuid", UsersRawRepositoryMock.USER_UUID_TO_UPDATE,
                        "userName", UsersRawRepositoryMock.USER_NAME_OTHER,
                        "userEmail", UsersRawRepositoryMock.USER_EMAIL_NEW)),
            GraphQlTestCaseEnum.NOK_AS_NOT_FOUND_BY_OTHER_USER_UUID_REGENERATE_API_TOKEN_MUTATION =>
                GetGraphQlRequest(
                    MUTATION_REGENERATE_API_TOKEN,
                    Primitives.Of("userUuid", UsersRawRepositoryMock.USER_UUID_TO_REGENERATE)),
            GraphQlTestCaseEnum.NOK_AS_NOT_FOUND_BY_OTHER_USER_UUID =>
                GetGraphQlRequest(
                    "query($userUuid: ID!) { user(user_uuid: $userUuid) { user_uuid } }",
                    Primitives.Of("userUuid", UsersRawRepositoryMock.USER_UUID_TO_UPDATE)),
            GraphQlTestCaseEnum.NOK_AS_NOT_FOUND_BY_FAKE_TASK_UUID =>
                GetGraphQlRequest(
                    "query($taskUuid: ID!) { task(task_uuid: $taskUuid) { task_uuid } }",
                    Primitives.Of("taskUuid", TasksRawRepositoryMock.TASK_UUID_NOK)),
            GraphQlTestCaseEnum.NOK_AS_BAD_REQUEST_BY_INVALID_TARGET_DATE_MUTATION =>
                GetGraphQlRequest(
                    "mutation($targetDate: String) { createTask(task_title: \"Task GraphQL\", target_date: $targetDate) { task_uuid } }",
                    Primitives.Of("targetDate", TasksRawRepositoryMock.TARGET_DATE_INVALID)),
            GraphQlTestCaseEnum.NOK_AS_BAD_REQUEST_BY_INVALID_TASK_TYPE_UPDATE_TASK_MUTATION =>
                GetGraphQlRequest(
                    MUTATION_UPDATE_TASK,
                    Primitives.Of(
                        "taskUuid", TasksRawRepositoryMock.TASK_UUID_TO_UPDATE,
                        "taskTitle", "Task actualizada",
                        "taskType", TasksRawRepositoryMock.TASK_TYPE_INVALID)),
            GraphQlTestCaseEnum.NOK_AS_NOT_FOUND_BY_TASK_OF_OTHER_USER_UPDATE_TASK_MUTATION =>
                GetGraphQlRequest(
                    MUTATION_UPDATE_TASK,
                    Primitives.Of(
                        "taskUuid", TasksRawRepositoryMock.TASK_UUID_TO_UPDATE,
                        "taskTitle", "Task de otro"),
                    UsersRawRepositoryMock.USER_API_TOKEN_TO_UPDATE),
            GraphQlTestCaseEnum.NOK_AS_UNAUTHORIZED_BY_INVALID_TOKEN =>
                GetGraphQlRequest("{ users { user_uuid } }", Primitives.Of(), UsersRawRepositoryMock.USER_API_TOKEN_NOK),
            _ => throw new ArgumentException("unknown test case " + useCase)
        };
    }

    private Dictionary<string, string> GetSearchRequest(string query) =>
        GetSearchRequest(query, Primitives.Of());

    private Dictionary<string, string> GetSearchRequest(string query, Dictionary<string, object?> variables) =>
        GetGraphQlRequest(query, variables, UsersRawRepositoryMock.USER_API_TOKEN_SEARCH);

    private Dictionary<string, string> GetGraphQlRequest(string query) =>
        GetGraphQlRequest(query, Primitives.Of());

    private Dictionary<string, string> GetGraphQlRequest(string query, Dictionary<string, object?> variables) =>
        GetGraphQlRequest(query, variables, UsersRawRepositoryMock.USER_API_TOKEN_OK);

    private Dictionary<string, string> GetGraphQlRequest(
        string query,
        Dictionary<string, object?> variables,
        string bearerToken) =>
        HttpRequestMock.GetInstance()
            .SetBearerToken(bearerToken)
            .SetPostRawParams(Primitives.Of("query", query, "variables", variables))
            .GetMockedInstance();
}
