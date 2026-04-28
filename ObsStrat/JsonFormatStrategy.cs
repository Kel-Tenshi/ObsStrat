using System;
using System.Text.Json;

namespace MonitoringSystem
{
    /// <summary>
    /// Стратегия: форматирование в JSON.
    /// </summary>
    public class JsonFormatStrategy : IFormatStrategy
    {
        public string Format(string message, DateTime timestamp)
        {
            var obj = new { Timestamp = timestamp, Message = message };
            return JsonSerializer.Serialize(obj);
        }
    }
}