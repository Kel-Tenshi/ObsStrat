using System;

namespace MonitoringSystem
{
    /// <summary>
    /// Конкретный обработчик: вывод уведомлений в консоль.
    /// </summary>
    public class ConsoleHandler : EventHandlerBase
    {
        public ConsoleHandler(IFormatStrategy strategy) : base(strategy) { }

        protected override void SendMessage(string message)
        {
            Console.WriteLine($"[Console Output] {message}");
        }

        protected override void LogResult()
        {
            Console.WriteLine("[ConsoleHandler]: Message sent to console.");
        }
    }
}