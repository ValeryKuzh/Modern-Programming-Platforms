using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Task2;

class Program
{
    private const string SOURCE_PATH = @"D:\repository\"; 
    private const string DESTINATION_PATH = @"D:\repository\copy\";
    
    public static void Main(string[] args)
    {
        var loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.AddConsole(); 
            builder.SetMinimumLevel(LogLevel.Information);
        });
        
        ILogger logger = loggerFactory.CreateLogger("FileCopier");
        
        int threads = 4;
        
        // Создаём копировщик
        var copier = new FileCopier(threads, SOURCE_PATH, DESTINATION_PATH, logger);
        var timer = new Stopwatch();
        
        timer.Start();
        
        copier.Copy();

        timer.Stop();
        
        Console.WriteLine($"Копирование завершено!\nЗатраченное время : {timer.Elapsed}");
    }
}