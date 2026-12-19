// Autor: Tomáš Kutil, C4c
// Projekt: Doctor Shift Planner (pololetní práce I., Plánování směn v malé nemocnici)
// Soubor: Logger.cs, thread-safe zápis událostí do log souboru

namespace App;

public static class Logger
{
    private static readonly object _lock = new(); // jen jedno vlákno zapisuje najednou
    private static StreamWriter? _writer;

    // Otevře log soubor (přidává na konec, takže log přežije restart aplikace).
    public static void Init(string path)
    {
        lock (_lock)
        {
            _writer = new StreamWriter(path, append: true) { AutoFlush = true };
            // AutoFlush = true: každý řádek se okamžitě zapíše na disk
        }
        Log("Aplikace spuštěna");
    }

    public static void Log(string message)
    {
        lock (_lock)
        {
            if (_writer == null) return;
            var thread = Thread.CurrentThread.Name ?? $"T{Environment.CurrentManagedThreadId}";
            _writer.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{thread}] {message}");
        }
    }

    public static void Close()
    {
        Log("Aplikace ukončena");
        lock (_lock)
        {
            _writer?.Dispose();
            _writer = null;
        }
    }
}