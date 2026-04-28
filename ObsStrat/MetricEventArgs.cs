using System;

namespace MonitoringSystem
{
    /// <summary>
    /// Аргументы события: тип события и упакованные данные метрики.
    /// </summary>
    public class MetricEventArgs : EventArgs
    {
        public string EventType { get; }
        public MetricData Data { get; }

        public MetricEventArgs(string eventType, MetricData data)
        {
            EventType = eventType ?? throw new ArgumentNullException(nameof(eventType));
            Data = data ?? throw new ArgumentNullException(nameof(data));
        }
    }
}