namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Collections.Generic;

    using Microsoft.Extensions.Logging;

    // Keeps every line written to the log, as it would read there, so that a test can check
    // what a line says and what it leaves out.
    internal sealed class RecordingLogger<T> : ILogger<T>
    {
        public List<Entry> Entries { get; } = new List<Entry>();

        public IDisposable BeginScope<TState>(TState state)
            where TState : notnull
        {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return true;
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
        {
            this.Entries.Add(new Entry(logLevel, formatter(state, exception), exception));
        }

        public record Entry(LogLevel Level, string Message, Exception Exception);
    }
}
