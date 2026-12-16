using System.Runtime.Serialization;

namespace TaskCSharp.Core.Domain.Rules;

/// <summary>
/// Base application exception with error code.
/// Mirrors PHP: AppException (base for all domain exceptions)
/// </summary>
[Serializable]
public abstract class AppException : Exception, IClientAware
{
    public string Code { get; }
    public bool IsClientAware { get; }

    protected AppException(string code, string message, bool clientAware = true, Exception? inner = null)
        : base(message, inner)
    {
        Code = code;
        IsClientAware = clientAware;
    }

    protected AppException(SerializationInfo info, StreamingContext context) : base(info, context)
    {
        Code = info.GetString("Code") ?? "UNKNOWN";
        IsClientAware = info.GetBoolean("IsClientAware");
    }

    [Obsolete("This API supports obsolete formatter-based serialization. It should not be called or extended by application code.", DiagnosticId = "SYSLIB0051", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
    public override void GetObjectData(SerializationInfo info, StreamingContext context)
    {
        base.GetObjectData(info, context);
        info.AddValue("Code", Code);
        info.AddValue("IsClientAware", IsClientAware);
    }
}