using System;

namespace MonitoringSystem
{
    /// <summary>
    /// Данные о событии мониторинга: название метрики, значение, порог и время.
    /// </summary>
    public class MetricData
    {
        public string MetricName { get; }
        public double Value { get; }
        public double Threshold { get; }
        public DateTime Timestamp { get; }

        public MetricData(string metricName, double value, double threshold, DateTime timestamp)
        {
            MetricName = metricName ?? throw new ArgumentNullException(nameof(metricName));
            Value = value;
            Threshold = threshold;
            Timestamp = timestamp;
        }

        public override string ToString() =>
            $"Metric: {MetricName}, Value: {Value} (Threshold: {Threshold})";
    }
}