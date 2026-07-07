using System.Reflection;
using Microsoft.Extensions.Logging;
using NLog.Config;
using Xunit;

namespace NLogLoggerBuilder.Tests;

/// <summary>
/// Test-only access to the builder's private members. FEATURE-001 is a behaviour-neutral
/// restructure, so the library API is left unchanged; these helpers reach the private
/// <c>ConvertToNLogLevel</c> method and <c>_loggingConfiguration</c> field via reflection and
/// assert on their public NLog surface.
/// </summary>
internal static class BuilderReflection
{
    internal static NLog.LogLevel ConvertToNLogLevel(LogLevel level)
    {
        MethodInfo? method = typeof(NLogLoggerProviderBuilder).GetMethod(
            "ConvertToNLogLevel",
            BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(method);

        object? result = method.Invoke(null, [level]);
        Assert.NotNull(result);
        return (NLog.LogLevel)result;
    }

    internal static LoggingConfiguration GetLoggingConfiguration(NLogLoggerProviderBuilder builder)
    {
        FieldInfo? field = typeof(NLogLoggerProviderBuilder).GetField(
            "_loggingConfiguration",
            BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.NotNull(field);

        object? value = field.GetValue(builder);
        Assert.NotNull(value);
        return (LoggingConfiguration)value;
    }
}
