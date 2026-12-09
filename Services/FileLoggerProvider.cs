
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace EmployeeManagementMAUI.Services
{
    // Provides a custom logger that writes messages to a local file
    public class FileLoggerProvider : ILoggerProvider
    {
        private readonly string _filePath;
        private readonly object _lock = new();

        public FileLoggerProvider()
        {
            // Store logs inside the application's private storage
            var logsDirectory = Path.Combine(
                FileSystem.AppDataDirectory,
                "Logs");

            Directory.CreateDirectory(logsDirectory);

            _filePath = Path.Combine(logsDirectory, "app.log");
        }

        public ILogger CreateLogger(string categoryName)
        {
            return new FileLogger(categoryName, _filePath, _lock);
        }

        public void Dispose()
        {
            // No persistent resources need to be disposed
        }
    }

    // Writes individual log messages to the log file
    internal class FileLogger : ILogger
    {
        private readonly string _categoryName;
        private readonly string _filePath;
        private readonly object _lock;

        public FileLogger(
            string categoryName,
            string filePath,
            object lockObject)
        {
            _categoryName = categoryName;
            _filePath = filePath;
            _lock = lockObject;
        }

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull
        {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel != LogLevel.None;
        }

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            var message = formatter(state, exception);

            var logEntry =
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} " +
                $"[{logLevel}] [{_categoryName}] {message}";

            if (exception != null)
            {
                logEntry += Environment.NewLine + exception;
            }

            try
            {
                lock (_lock)
                {
                    File.AppendAllText(
                        _filePath,
                        logEntry + Environment.NewLine);
                }
            }
            catch (Exception fileException)
            {
                // Logging failures should not crash the application.
                Debug.WriteLine(
                    $"Unable to write log file: {fileException.Message}");
            }
        }
    }
}
