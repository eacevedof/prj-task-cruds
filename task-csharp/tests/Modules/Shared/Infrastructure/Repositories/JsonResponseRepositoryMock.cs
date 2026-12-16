using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Shared.Infrastructure.Components.Json;

namespace TaskCSharp.Tests.Modules.Shared.Infrastructure.Repositories;

/// <summary>
/// Reads the API envelope {code, status, errors[], data}.
/// Mirrors Java: JsonResponseRepositoryMock
/// </summary>
public sealed class JsonResponseRepositoryMock
{
    private Dictionary<string, object?> _responseArray;

    public JsonResponseRepositoryMock(string responseContent) =>
        _responseArray = Primitives.GetPrimitives(JsonSerializer.GetInstance().GetDecoded(responseContent));

    public JsonResponseRepositoryMock(IDictionary<string, object?> responseArray) =>
        _responseArray = new Dictionary<string, object?>(responseArray);

    public static JsonResponseRepositoryMock FromPrimitives(string responseContent) => new(responseContent);

    public static JsonResponseRepositoryMock FromBody(IDictionary<string, object?> body) => new(body);

    public int GetCode() => Primitives.GetInt(_responseArray.TryGetValue("code", out var code) ? code : null);

    public bool GetStatus() => _responseArray.TryGetValue("status", out var status) && status is true;

    public List<string> GetErrors()
    {
        var errors = new List<string>();
        if (_responseArray.TryGetValue("errors", out var rawErrors) && rawErrors is IEnumerable<object?> list)
        {
            foreach (var error in list)
                errors.Add(Convert.ToString(error) ?? "");
        }
        return errors;
    }

    public Dictionary<string, object?> GetData() =>
        Primitives.GetPrimitives(_responseArray.TryGetValue("data", out var data) ? data : null);

    public void ResetAll() => _responseArray = new();
}
