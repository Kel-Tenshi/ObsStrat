using System;

namespace MonitoringSystem
{
    /// <summary>
    /// Базовый класс обработчика событий.
    /// </summary>
    public abstract class EventHandlerBase
    {
        protected IFormatStrategy _formatStrategy;

        protected EventHandlerBase(IFormatStrategy strategy)
        {
            _formatStrategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }

        /// <summary>Позволяет сменить стратегию во время выполнения.</summary>
        public void SetStrategy(IFormatStrategy strategy)
        {
            _formatStrategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }

        /// <summary>
        /// Шаблонный метод: фиксированный скелет обработки события.
        /// </summary>
        public void ProcessEvent(MetricEventArgs e)
        {
            var message = FormatMessage(e.EventType, e.Data);   // шаг 1
            SendMessage(message);                               // шаг 2
            LogResult();                                        // шаг 3 (hook)
        }

        /// <summary>Формирует базовое сообщение и применяет стратегию форматирования.</summary>
        protected virtual string FormatMessage(string eventType, MetricData data)
        {
            string baseMessage = $"{eventType}: {data}";
            return _formatStrategy.Format(baseMessage, data.Timestamp);
        }

        /// <summary>Абстрактный метод отправки – реализуется в конкретных каналах.</summary>
        protected abstract void SendMessage(string message);

        /// <summary>Hook-метод с пустой реализацией по умолчанию.</summary>
        protected virtual void LogResult() { }
    }
}