using Microsoft.Extensions.Logging;

namespace MB.Application.Logging;

public static class LogFormatting
{
    public static string Format<T>(string method, string message) =>
        $"{typeof(T).Name} - {method} - {message}";

}

public static class LoggerExtensions
{
    public static void Warning<T>(this ILogger logger, string method, string message, params object?[] args) =>
       logger.LogWarning(LogFormatting.Format<T>(method, message), args);
    public static void Info<T>(this ILogger logger, string method, string message, params object?[] args) =>
        logger.LogInformation(LogFormatting.Format<T>(method, message), args);

    public static void Debug<T>(this ILogger logger, string method, string message, params object?[] args) =>
        logger.LogDebug(LogFormatting.Format<T>(method, message), args);

    public static void Error<T>(this ILogger logger, Exception ex, string method, string message, params object?[] args) =>
        logger.LogError(ex, LogFormatting.Format<T>(method, message), args);
}

