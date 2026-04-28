using System;

namespace MonitoringSystem
{
    /// <summary>
    /// Конкретный обработчик: имитация отправки email (вывод в консоль).
    /// </summary>
    public class EmailHandler : EventHandlerBase
    {
        private readonly string _recipient;

        public EmailHandler(IFormatStrategy strategy, string recipient) : base(strategy)
        {
            _recipient = recipient ?? throw new ArgumentNullException(nameof(recipient));
        }

        protected override void SendMessage(string message)
        {
            // Имитация отправки
            Console.WriteLine($"[Email to {_recipient}]: {message}");
        }

        protected override void LogResult()
        {
            Console.WriteLine($"[EmailHandler]: Email sent to {_recipient}");
        }
    }
}