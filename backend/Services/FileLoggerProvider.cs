using System.Collections.Concurrent;

namespace SecureStudentPortal.Api.Services;

/// <summary>
/// A very small file logger (about 60 lines, no NuGet package).
///
/// Why we need it: the security requirement says technical details must go to a
/// PROTECTED application log, while the user only sees a short general message.
/// The "logs" folder holds those details. In a real deployment you would point
/// this at a log server and restrict who can read the folder.
/// </summary>
public sealed class FileLoggerProvider : ILoggerProvider
{
    private readonly string _directory;
    private readonly object _writeLock = new();

    public FileLoggerProvider(string directory)
    {
        _directory = directory;
        Directory.CreateDirectory(_directory);
    }

    public ILogger CreateLogger(string categoryName) => new FileLogger(_directory, categoryName, _writeLock);

    public void Dispose() { }

    private sealed class FileLogger : ILogger
    {
        private readonly string _directory;
        private readonly string _category;
        private readonly object _lock;

        public FileLogger(string directory, string category, object writeLock)
        {
            _directory = directory;
            _category = category;
            _lock = writeLock;
        }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Information;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{logLevel}] {_category} - {formatter(state, exception)}";
            if (exception is not null)
                line += Environment.NewLine + exception;

            var file = Path.Combine(_directory, $"app-{DateTime.Now:yyyy-MM-dd}.log");

            lock (_lock)
            {
                try
                {
                    File.AppendAllText(file, line + Environment.NewLine);
                }
                catch (IOException)
                {
                    // Never let logging break the request.
                }
            }
        }
    }
}
