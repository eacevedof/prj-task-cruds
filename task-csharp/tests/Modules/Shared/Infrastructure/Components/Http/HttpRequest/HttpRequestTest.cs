using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Shared.Domain.Enums;
using TaskCSharp.Modules.Shared.Infrastructure.Components.HttpRequester;
using TaskCSharp.Modules.Users.Application.GetUser;
using TaskCSharp.Tests.Modules.Shared.Infrastructure.Components.Http.HttpRequest.Mothers;
using TaskCSharp.Tests.TestCase;
using Xunit;

namespace TaskCSharp.Tests.Modules.Shared.Infrastructure.Components.Http.HttpRequest;

public sealed class HttpRequestTest : AbstractTestCase
{
    static HttpRequestTest()
    {
        Bootstrap.RunWithoutDb();
    }

    public static IEnumerable<object[]> GetTestCases() =>
        RequestMetadataTestCaseEnum.VALUES.Select(value => new object[] { value });

    [Theory]
    [MemberData(nameof(GetTestCases))]
    public void TestMetadataReachesInputDto(string requestMetadataTestCaseEnum)
    {
        var requestMetadataRequestMother = RequestMetadataRequestMother.GetInstance();
        requestMetadataRequestMother.LoadRequestByTestCase(requestMetadataTestCaseEnum);

        var requestMetadata = HttpRequester.GetInstance().GetMetadata();
        var expectedMetadata = requestMetadataRequestMother.GetExpectedMetadataByTestCase(requestMetadataTestCaseEnum);
        Assert.Equal(expectedMetadata, requestMetadata);

        var getUserDto = GetUserDto.FromPrimitives(Primitives.Merge(requestMetadata, Primitives.Of("userUuid", "any-uuid")));
        Assert.Equal(expectedMetadata["userIpAddress"], getUserDto.UserIpAddress);
        Assert.Equal(expectedMetadata["userBrowser"], getUserDto.UserBrowser);
        Assert.Equal(expectedMetadata["userBrowserVersion"], getUserDto.UserBrowserVersion);
        Assert.Equal(expectedMetadata["userOs"], getUserDto.UserOs);
        Assert.Equal(expectedMetadata["userTimeZone"], getUserDto.UserTimeZone);
        Assert.Equal(expectedMetadata["userLanguageCode"], getUserDto.UserLanguageCode);
        Assert.Equal("any-uuid", getUserDto.UserUuid);
    }

    [Fact]
    public void TestDtoWithoutMetadataFallsBackToDefaultLanguage()
    {
        var getUserDto = GetUserDto.FromPrimitives(Primitives.Of("userUuid", "any-uuid"));
        Assert.Equal("", getUserDto.UserIpAddress);
        Assert.Equal(LanguageCodeEnum.EN, getUserDto.UserLanguageCode);
    }
}
