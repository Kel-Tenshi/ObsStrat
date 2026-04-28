using System;
using System.IO;

namespace MonitoringSystem
{
    /// <summary>
    /// Конкретный обработчик: запись уведомлений в файл.
    /// </summary>
    public class FileHandler : EventHandlerBase
    {
        private readonly string _filePath;

        public FileHandler(IFormatStrategy strategy, string filePath) : base(strategy)
        {
            _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        }

        protected override void SendMessage(string message)
        {
            File.AppendAllText(_filePath, message + Environment.NewLine);
        }

        protected override void LogResult()
        {
            Console.WriteLine($"[FileHandler]: Message written to {_filePath}");
        }
    }
}