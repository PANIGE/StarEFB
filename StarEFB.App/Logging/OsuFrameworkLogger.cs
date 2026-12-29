using System;
using Microsoft.Extensions.Logging;
using FrameworkLogger = osu.Framework.Logging.Logger;
using FrameworkLogLevel = osu.Framework.Logging.LogLevel;

namespace StarEFB.App.Logging;

public class OsuFrameworkLogger<T> : ILogger<T>
{
  private readonly string _categoryName;
  private readonly string _loggerName;

  public OsuFrameworkLogger(string loggerName = "runtime")
  {
    _categoryName = typeof(T).Name;
    _loggerName = loggerName;
  }

  public IDisposable? BeginScope<TState>(TState state) where TState : notnull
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

    string message = $"[{_categoryName}] {formatter(state, exception)}";
    FrameworkLogLevel mappedLevel = MapLogLevel(logLevel);

    if (exception != null)
      FrameworkLogger.Error(exception, message, _loggerName);
    else
      FrameworkLogger.Log(message, _loggerName, mappedLevel);
  }

  private static FrameworkLogLevel MapLogLevel(LogLevel logLevel)
  {
    return logLevel switch
    {
      LogLevel.Trace or LogLevel.Debug => FrameworkLogLevel.Verbose,
      LogLevel.Information => FrameworkLogLevel.Important,
      LogLevel.Warning or LogLevel.Error or LogLevel.Critical => FrameworkLogLevel.Error,
      _ => FrameworkLogLevel.Verbose
    };
  }
}