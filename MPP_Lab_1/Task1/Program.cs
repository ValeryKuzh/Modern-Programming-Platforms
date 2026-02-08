namespace Task1;

class Program
{
    public static void Main()
    {
        using (var queue = new TaskQueue(5))
        {
            for (int i = 0; i < 10; i++)
            {
                int taskId = i;
                queue.EnqueueTask(() =>
                {
                    Console.WriteLine($"Задача {taskId} начала работу в потоке {Thread.CurrentThread.ManagedThreadId}");
                    Thread.Sleep(500);
                    Console.WriteLine($"Задача {taskId} завершена");
                });
            }
            Console.WriteLine("Все задачи добавлены в очередь.");
        }
    }
}
