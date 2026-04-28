using System;

namespace MonitoringSystem
{
    /// <summary>
    /// Стратегия: форматирование в HTML-разметку.
    /// </summary>
    public class HtmlFormatStrategy : IFormatStrategy
    {
        public string Format(string message, DateTime timestamp) =>
            $"<html><body><p><strong>{timestamp:yyyy-MM-dd HH:mm:ss}</strong>: {message}</p></body></html>";
    }
}