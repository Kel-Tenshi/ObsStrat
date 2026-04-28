using System;

namespace MonitoringSystem
{
    /// <summary>
    /// Стратегия: простой текстовый формат.
    /// </summary>
    public class TextFormatStrategy : IFormatStrategy
    {
        public string Format(string message, DateTime timestamp) =>
            $"[{timestamp:yyyy-MM-dd HH:mm:ss}] {message}";
    }
}