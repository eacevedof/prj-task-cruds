using System.Collections.Generic;

namespace TaskCSharp.Core.Domain.Rules;

/// <summary>
/// Exception with field-level validation errors.
/// Mirrors PHP: FieldsException + ErrorStackTrait
/// </summary>
public class FieldsException : AppException
{
    private readonly Dictionary<string, List<string>> _errors = [];

    public FieldsException(string code, string message) : base(code, message, true) { }

    public void AddError(string field, string message)
    {
        if (!_errors.ContainsKey(field))
            _errors[field] = [];
        _errors[field].Add(message);
    }

    public IReadOnlyDictionary<string, List<string>> GetErrors() => _errors;

    public object? GetErrorStack() => _errors.Count > 0 ? _errors : null;

    public bool HasErrors => _errors.Count > 0;
}