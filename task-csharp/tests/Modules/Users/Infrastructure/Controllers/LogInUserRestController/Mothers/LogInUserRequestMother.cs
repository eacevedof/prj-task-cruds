using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Tests.Modules.Shared.Infrastructure.Components;
using TaskCSharp.Tests.Modules.Shared.Infrastructure.Repositories;

namespace TaskCSharp.Tests.Modules.Users.Infrastructure.Controllers.LogInUserRestController.Mothers;

public sealed class LogInUserRequestMother
{
    public static LogInUserRequestMother GetInstance() => new();

    public Dictionary<string, string> GetRequestByTestCase(string useCase) => useCase switch
    {
        LogInUserTestCaseEnum.OK_AS_SUCCESS_BY_VALID_CREDENTIALS_WITH_OTHER_CASE =>
            HttpRequestMock.GetInstance()
                .SetPostRawParams(Primitives.Of(
                    "user_name", UsersRawRepositoryMock.USER_NAME_TO_LOG_IN.ToUpperInvariant(),
                    "password", UsersRawRepositoryMock.USER_PASSWORD_TO_LOG_IN))
                .GetMockedInstance(),
        LogInUserTestCaseEnum.NOK_AS_UNAUTHORIZED_BY_WRONG_PASSWORD =>
            HttpRequestMock.GetInstance()
                .SetPostRawParams(Primitives.Of(
                    "user_name", UsersRawRepositoryMock.USER_NAME_TO_LOG_IN,
                    "password", UsersRawRepositoryMock.USER_PASSWORD_NOK))
                .GetMockedInstance(),
        LogInUserTestCaseEnum.NOK_AS_UNAUTHORIZED_BY_UNKNOWN_USER_NAME =>
            HttpRequestMock.GetInstance()
                .SetPostRawParams(Primitives.Of(
                    "user_name", UsersRawRepositoryMock.USER_NAME_NOK,
                    "password", UsersRawRepositoryMock.USER_PASSWORD_TO_LOG_IN))
                .GetMockedInstance(),
        LogInUserTestCaseEnum.NOK_AS_UNAUTHORIZED_BY_USER_WITHOUT_PASSWORD =>
            HttpRequestMock.GetInstance()
                .SetPostRawParams(Primitives.Of(
                    "user_name", UsersRawRepositoryMock.USER_NAME_OK,
                    "password", UsersRawRepositoryMock.USER_PASSWORD_TO_LOG_IN))
                .GetMockedInstance(),
        _ => throw new ArgumentException("unknown test case " + useCase)
    };
}
