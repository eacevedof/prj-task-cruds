using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Domain.Enums;
using TaskCSharp.Modules.Users.Domain.Enums;
using TaskCSharp.Tests.Modules.Shared.Infrastructure.Repositories;
using TaskCSharp.Tests.Modules.Users.Infrastructure.Controllers.LogInUserRestController.Mothers;
using TaskCSharp.Tests.TestCase;
using Xunit;

namespace TaskCSharp.Tests.Modules.Users.Infrastructure.Controllers.LogInUserRestController;

public sealed class LogInUserRestControllerTest : AbstractTestCase
{
    static LogInUserRestControllerTest()
    {
        Bootstrap.RunWithTestDb("log-in");
    }

    [Fact]
    public void TestOkAsSuccessByValidCredentialsWithOtherCase()
    {
        var httpResponse = GetHttpResponseByTestCase(LogInUserTestCaseEnum.OK_AS_SUCCESS_BY_VALID_CREDENTIALS_WITH_OTHER_CASE);
        AssertEquals(ExceptionEnum.CODE_OK, httpResponse.StatusCode);
        var loggedInUser = JsonResponseRepositoryMock.FromBody(httpResponse.Body).GetData();
        AssertEquals(UsersRawRepositoryMock.USER_UUID_TO_LOG_IN, loggedInUser.GetValueOrDefault("user_uuid"));
        AssertNotEmpty(loggedInUser.GetValueOrDefault("api_token"));
        AssertArrayNotHasKey("password_hash", loggedInUser);
    }

    [Fact]
    public void TestNokAsUnauthorizedByWrongPassword() =>
        AssertUnauthorizedWithGenericMessage(LogInUserTestCaseEnum.NOK_AS_UNAUTHORIZED_BY_WRONG_PASSWORD);

    [Fact]
    public void TestNokAsUnauthorizedByUnknownUserName() =>
        AssertUnauthorizedWithGenericMessage(LogInUserTestCaseEnum.NOK_AS_UNAUTHORIZED_BY_UNKNOWN_USER_NAME);

    [Fact]
    public void TestNokAsUnauthorizedByUserWithoutPassword() =>
        AssertUnauthorizedWithGenericMessage(LogInUserTestCaseEnum.NOK_AS_UNAUTHORIZED_BY_USER_WITHOUT_PASSWORD);

    private void AssertUnauthorizedWithGenericMessage(string useCase)
    {
        var httpResponse = GetHttpResponseByTestCase(useCase);
        AssertEquals(ExceptionEnum.CODE_UNAUTHORIZED, httpResponse.StatusCode);
        AssertEquals(
            new List<string> { UsersMessageEnum.INVALID_USER_NAME_OR_PASSWORD },
            JsonResponseRepositoryMock.FromBody(httpResponse.Body).GetErrors());
    }

    private (int StatusCode, IDictionary<string, object?> Body) GetHttpResponseByTestCase(string useCase)
    {
        LogInUserRequestMother.GetInstance().GetRequestByTestCase(useCase);
        return LogInUserRestControllerMother.GetControllerInstance().Invoke();
    }
}
