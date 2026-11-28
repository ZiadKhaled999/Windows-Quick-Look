using Microsoft.Extensions.Logging;

namespace QuickLook.Services;

public static class LoggingService
{
    public static ILoggerFactory Factory { get; } = LoggerFactory.Create(b =>
    {
        b.AddDebug();
        b.SetMinimumLevel(LogLevel.Debug);
    });

    public static ILogger<T> Create<T>() => Factory.CreateLogger<T>();
}
