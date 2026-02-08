namespace Task1;

using System;
using System.Collections.Generic;
using System.Threading;

public class TaskQueue : IDisposable
{
    private readonly Queue<Action> _tasks = new();
    private readonly List<Thread> _workers = new();
    private bool _isStopped;

    public TaskQueue(int threadCount)
    {
        for (int i = 0; i < threadCount; i++)
        {
            var worker = new Thread(WorkerLoop);
            worker.IsBackground = true;
            worker.Start();
            _workers.Add(worker);
        }
    }

    /// <summary>
    /// Добавляет задачу в очередь
    /// </summary>
    public void EnqueueTask(Action task)
    {
        lock (_tasks)
        {
            _tasks.Enqueue(task);
            Monitor.Pulse(_tasks);
        }
    }

    /// <summary>
    /// Основной цикл потока
    /// </summary>
    private void WorkerLoop()
    {
        while (true)
        {
            Action task = null;
            lock (_workers)
            {
                while (_tasks.Count == 0 && !_isStopped)
                    Monitor.Wait(_workers);

                if (_isStopped && _tasks.Count == 0)
                    return;

                task = _tasks.Dequeue();
            }

            try
            {
                task?.Invoke();
            }
            catch
            {
                
            }
        }
    }

    /// <summary>
    /// Остановка пула потоков
    /// </summary>
    public void Dispose()
    {
        lock (_workers)
        {
            _isStopped = true;
            Monitor.PulseAll(_workers); // будим все потоки
        }

        foreach (var thread in _workers)
            thread.Join();
    }
}