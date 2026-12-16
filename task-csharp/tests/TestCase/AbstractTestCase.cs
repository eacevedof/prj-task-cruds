using System.Collections;
using TaskCSharp.Modules.Shared.Infrastructure.Components.HttpRequester;
using Xunit;

namespace TaskCSharp.Tests.TestCase;

/// <summary>
/// Base for tests: resets the current request context before each test and provides PHPUnit-like assertions.
/// Mirrors Java: testcase.AbstractTestCase
/// </summary>
public abstract class AbstractTestCase
{
    protected AbstractTestCase()
    {
        HttpRequestContext.GetInstance().LoadHttpRequest(HttpRequest.GetEmpty());
    }

    protected static void AssertEquals(object? expected, object? actual, string? message = null)
    {
        if (expected is IEnumerable expectedEnumerable && actual is IEnumerable actualEnumerable &&
            expected is not string && actual is not string)
        {
            Assert.Equal(
                expectedEnumerable.Cast<object?>().ToList(),
                actualEnumerable.Cast<object?>().ToList());
            return;
        }
        if (message == null) Assert.Equal(expected, actual);
        else Assert.Equal(expected, actual);
    }

    protected static void AssertNotEquals(object? notExpected, object? actual) =>
        Assert.NotEqual(notExpected, actual);

    protected static void AssertEmpty(object? actual) =>
        Assert.True(IsEmpty(actual), "expected empty, got " + actual);

    protected static void AssertNotEmpty(object? actual) =>
        Assert.False(IsEmpty(actual), "expected not empty, got " + actual);

    protected static void AssertNull(object? actual) => Assert.Null(actual);

    protected static void AssertContains(object? needle, IEnumerable? haystack)
    {
        Assert.NotNull(haystack);
        Assert.Contains(needle, haystack.Cast<object?>());
    }

    protected static void AssertCount(int expectedCount, IEnumerable? haystack)
    {
        Assert.NotNull(haystack);
        Assert.Equal(expectedCount, haystack.Cast<object?>().Count());
    }

    protected static void AssertArrayNotHasKey(string key, IDictionary<string, object?> array) =>
        Assert.False(array.ContainsKey(key), "did not expect key " + key);

    protected static void AssertStringContainsString(string needle, string? haystack)
    {
        Assert.NotNull(haystack);
        Assert.Contains(needle, haystack);
    }

    protected static void AssertStringNotContainsString(string needle, string? haystack)
    {
        Assert.NotNull(haystack);
        Assert.DoesNotContain(needle, haystack);
    }

    protected static void AssertStringStartsWith(string prefix, string? text)
    {
        Assert.NotNull(text);
        Assert.StartsWith(prefix, text);
    }

    private static bool IsEmpty(object? actual)
    {
        if (actual is null || actual is string s && s.Length == 0 || actual is bool b && !b) return true;
        if (actual is int i) return i == 0;
        if (actual is long l) return l == 0;
        if (actual is double d) return d == 0;
        if (actual is ICollection collection) return collection.Count == 0;
        if (actual is IDictionary<string, object?> map) return map.Count == 0;
        if (actual is System.Collections.IEnumerable enumerable && actual is not string)
            return !enumerable.Cast<object?>().Any();
        return false;
    }
}
