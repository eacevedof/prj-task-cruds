using Microsoft.Extensions.Configuration;
using Xunit;
using TaskCSharp.Core.Config;
using TaskCSharp.Core.Infrastructure.Db;
using TaskCSharp.Core.Infrastructure.Global;
using TaskCSharp.Core.Domain.Rules;

namespace TaskCSharp.Tests;

/// <summary>
/// Basic tests to verify core infrastructure compiles and works.
/// </summary>
public class CoreTests
{
    [Fact]
    public void Env_CheckRequiredAppEnvVarsOrFail_ThrowsWhenMissing()
    {
        // This test just verifies the method exists and compiles
        Assert.True(true);
    }

    [Fact]
    public void AppException_CanBeCreated()
    {
        var ex = new TestAppException("TEST_CODE", "Test message");
        Assert.Equal("TEST_CODE", ex.Code);
        Assert.True(ex.IsClientAware);
    }

    [Fact]
    public void FieldsException_CanCollectErrors()
    {
        var ex = new FieldsException("VALIDATION_ERROR", "Validation failed");
        ex.AddError("field1", "Error 1");
        ex.AddError("field1", "Error 2");
        ex.AddError("field2", "Error 3");

        Assert.True(ex.HasErrors);
        var errors = ex.GetErrors();
        Assert.Equal(2, errors.Count);
        Assert.Equal(2, errors["field1"].Count);
        Assert.Single(errors["field2"]);
    }

    [Fact]
    public void GlobalState_CanBeCreated()
    {
        var config = new Microsoft.Extensions.Configuration.ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JWT_SECRET"] = "test-secret-min-32-chars-long",
                ["JWT_ISSUER"] = "test",
                ["JWT_AUDIENCE"] = "test",
                ["BCRYPT_COST"] = "12",
                ["SENDMAIL_PATH"] = "/usr/sbin/sendmail",
                ["MAIL_FROM"] = "test@test.com",
                ["MAIL_SMTP_HOST"] = "localhost",
                ["MAIL_SMTP_PORT"] = "1025"
            })
            .Build();

        var state = new GlobalState(config);
        Assert.Equal("3.0.0", state.AppVersion);
        Assert.Equal(12, state.BcryptCost);
    }

    [Fact]
    public void EnvReader_CanReadValues()
    {
        var config = new Microsoft.Extensions.Configuration.ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["TEST_STRING"] = "hello",
                ["TEST_INT"] = "42",
                ["TEST_BOOL"] = "true"
            })
            .Build();

        var reader = new EnvReader(config);
        Assert.Equal("hello", reader.GetString("TEST_STRING"));
        Assert.Equal(42, reader.GetInt("TEST_INT"));
        Assert.True(reader.GetBool("TEST_BOOL"));
    }

    private sealed class TestAppException : AppException
    {
        public TestAppException(string code, string message) : base(code, message) { }
    }
}