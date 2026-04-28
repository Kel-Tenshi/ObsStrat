using System;
using MonitoringSystem;

class Program
{
    static void Main()
    {
        var monitor = new EventMonitor();

        // Создаём обработчики с разными стратегиями форматирования
        var textConsole = new ConsoleHandler(new TextFormatStrategy());
        var jsonFile = new FileHandler(new JsonFormatStrategy(), "alerts.log");
        var htmlEmail = new EmailHandler(new HtmlFormatStrategy(), "admin@example.com");

        // Подписка на события (паттерн Observer)
        monitor.OnMetricExceeded += textConsole.ProcessEvent;
        monitor.OnMetricExceeded += jsonFile.ProcessEvent;
        monitor.OnMetricExceeded += htmlEmail.ProcessEvent;

        Console.WriteLine("=== Система мониторинга запущена ===");

        // Проверка метрик: некоторые превышают порог
        monitor.CheckMetric("CPU Usage", 85.5, 80.0);       // событие
        monitor.CheckMetric("Memory Usage", 60.0, 90.0);    // нет события
        monitor.CheckMetric("Network Traffic", 150.0, 100.0); // событие

        // Динамическая смена стратегии у одного обработчика
        Console.WriteLine("\n--- Смена стратегии для ConsoleHandler на JSON ---");
        textConsole.SetStrategy(new JsonFormatStrategy());
        monitor.CheckMetric("CPU Usage", 92.0, 80.0);

        Console.WriteLine("\n=== Работа системы завершена ===");
    }
}