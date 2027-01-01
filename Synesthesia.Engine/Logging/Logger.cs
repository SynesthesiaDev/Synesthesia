using System.Globalization;
using Pastel;
using SDL3;
using Synesthesia.Utils.Events;
using Synesthesia.Utils.Pooling;

namespace Synesthesia.Engine.Logging;

public static class Logger
{
    public static bool Enabled { get; set; } = true;

    private static LogSeverity error { get; } = new("Error", ConsoleColor.Red, "#E69798");
    private static LogSeverity warning { get; } = new("Warning", ConsoleColor.Yellow, "#E6E697");
    private static LogSeverity debug { get; } = new("Debug", null, "#B2C9F0");
    private static LogSeverity verbose { get; } = new("Verbose", ConsoleColor.Gray, "#7E93B9");

    public static LogCategory Runtime { get; } = new("Runtime");
    public static LogCategory Platform { get; } = new("Platform");

    public static LogCategory Dependency { get; } = new("Dependency");
    public static LogCategory Input { get; } = new("Input");
    public static LogCategory Audio { get; } = new("Audio");
    public static LogCategory Network { get; } = new("Network");
    public static LogCategory Render { get; } = new("Render");
    public static LogCategory Database { get; } = new("Database");
    public static LogCategory Io { get; } = new("IO");

    public record LogSeverity(string Name, ConsoleColor? ConsoleColor = null, string DebugOverlayColor = "#4f4f4f");

    public record LogCategory(string Name);

    private static readonly FastObjectPool<LogEvent> event_pool = new FastObjectPool<LogEvent>(() => new LogEvent(string.Empty, verbose, Runtime, true), 2);

    public class LogEvent(string message, LogSeverity severity, LogCategory category, bool displayTimestamp)
    {
        public string Message = message;
        public LogSeverity Severity = severity;
        public LogCategory Category = category;
        public bool DisplayTimestamp = displayTimestamp;
    }

    public static readonly EventDispatcher<LogEvent> ON_LOG = new EventDispatcher<LogEvent>();

    private static void log(string message, LogSeverity severity, LogCategory category, bool displayTimestamp)
    {
        if (!Enabled) return;

        var logString = "";

        if (displayTimestamp)
        {
            var formattedTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            logString += $"({formattedTime}) ";
        }

        logString += $"[{severity.Name}/{category.Name}]: {message}";

        if (severity.ConsoleColor != null)
        {
            logString = logString.Pastel(severity.ConsoleColor.Value);
        }

        var logEvent = event_pool.Rent();
        try
        {
            logEvent.Category = category;
            logEvent.DisplayTimestamp = displayTimestamp;
            logEvent.Message = message;
            logEvent.Severity = severity;
            ON_LOG.Dispatch(logEvent);
        }
        finally
        {
            event_pool.Return(logEvent);
        }

        Console.WriteLine(logString);
    }

    public static void Debug(string message) => log(message, debug, Runtime, displayTimestamp: true);
    public static void Verbose(string message) => log(message, verbose, Runtime, displayTimestamp: true);
    public static void Warning(string message) => log(message, warning, Runtime, displayTimestamp: true);
    public static void Error(string message) => log(message, error, Runtime, displayTimestamp: true);

    public static void Debug(string message, LogCategory category) => log(message, debug, category, displayTimestamp: true);
    public static void Verbose(string message, LogCategory category) => log(message, verbose, category, displayTimestamp: true);
    public static void Warning(string message, LogCategory category) => log(message, warning, category, displayTimestamp: true);
    public static void Error(string message, LogCategory category) => log(message, error, category, displayTimestamp: true);

    public static void Exception(Exception exception, LogCategory category)
    {
        while (true)
        {
            log(exception.ToString(), error, category, displayTimestamp: true);
            if (exception.InnerException != null)
            {
                exception = exception.InnerException;
                continue;
            }

            break;
        }
    }

    public static void EmptyLine() => Console.WriteLine(string.Empty);

    public static void SDLLog(IntPtr userData, SDL.LogCategory logCategory, SDL.LogPriority priority, string message)
    {
        Verbose(message, Platform);
    }
}
