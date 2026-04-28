using System;

namespace MonitoringSystem
{
    /// <summary>
    /// Интерфейс стратегии форматирования сообщений.
    /// </summary>
    public interface IFormatStrategy
    {
        string Format(string message, DateTime timestamp);
    }
}