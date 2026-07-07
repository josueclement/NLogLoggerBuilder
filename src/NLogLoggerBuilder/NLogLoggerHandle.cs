using ILogger = Microsoft.Extensions.Logging.ILogger;
using NLog.Extensions.Logging;
using NLog;
using System;

namespace NLogLoggerBuilder;

/// <summary>
/// Owns the lifetime of a logger built by <see cref="NLogLoggerProviderBuilder"/>.
/// Holds the underlying <see cref="LogFactory"/> and <see cref="NLogLoggerProvider"/>, exposes the
/// built <see cref="ILogger"/>, and gives the caller deterministic <see cref="Flush"/> and
/// <see cref="Dispose"/> control. Dispose flushes buffered targets (async/file/database) and shuts
/// the factory down so nothing is left running.
/// </summary>
/// <remarks>
/// The instance owns the <see cref="LogFactory"/>; dispose it (e.g. with a <c>using</c> statement)
/// when the application shuts down so buffered log entries are not lost.
/// </remarks>
public sealed class NLogLoggerHandle : IDisposable
{
    private readonly LogFactory _logFactory;
    private readonly NLogLoggerProvider _provider;
    private bool _disposed;

    internal NLogLoggerHandle(LogFactory logFactory, NLogLoggerProvider provider, ILogger logger)
    {
        _logFactory = logFactory;
        _provider = provider;
        Logger = logger;
    }

    /// <summary>
    /// Gets the built <see cref="ILogger"/>.
    /// </summary>
    public ILogger Logger { get; }

    /// <summary>
    /// Flush any buffered log entries to their targets without tearing the logger down.
    /// </summary>
    /// <exception cref="ObjectDisposedException">The handle has already been disposed.</exception>
    public void Flush()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(NLogLoggerHandle));

        _logFactory.Flush();
    }

    /// <summary>
    /// Flush buffered log entries and shut the owned <see cref="LogFactory"/> down, releasing its
    /// targets. Safe to call more than once.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;

        // Flush first so buffered targets are not lost, then close targets and release resources.
        _logFactory.Flush();
        _provider.Dispose();
        _logFactory.Shutdown();
        _logFactory.Dispose();
    }
}
