using Microsoft.Extensions.Logging;

namespace Task2;

public class FileCopier
{
    private ILogger _logger;
    
    private readonly FileFinder _fileFinder;
    private readonly int _threadCount;
    private readonly string _sourceDir;
    private readonly string _destDir;

    private volatile bool _isFinderFinished;

    public bool IsCoping { get; private set; }

    public FileCopier(int threadCount, string srcPath, string destPath, ILogger logger)
    {
        _logger = logger;
        
        _threadCount = threadCount;
        _sourceDir = srcPath;
        _destDir = destPath;

        _fileFinder = new FileFinder(srcPath);
        _fileFinder.SearchCompleted += () =>
        {
            _logger.LogInformation("Поиск файлов завершён");
            _isFinderFinished = true;
        };
    }

    public void Copy()
    {
        IsCoping = true;

        var finderThread = new Thread(_fileFinder.PassDirectories);
        finderThread.Start();

        var workers = new List<Thread>();
        for (int i = 0; i < _threadCount; i++)
        {
            var t = new Thread(CopyItem);
            t.Start();
            workers.Add(t);
        }

        foreach (var t in workers)
            t.Join();

        IsCoping = false;
    }

    private void CopyItem()
    {
        while (!_isFinderFinished || _fileFinder.CopingPaths.Count > 0)
        {
            string relativePath = null;

            lock (_fileFinder.CopingPaths)
            {
                if (_fileFinder.CopingPaths.Count > 0)
                {
                    relativePath = _fileFinder.CopingPaths.Dequeue();
                }
                else if (_isFinderFinished)
                {
                    _logger.LogInformation("Поток завершил работу"); 
                    return;
                }
            }

            if (relativePath == null)
            {
                Thread.Sleep(10);
                continue;
            }

            var srcPath = Path.Combine(_sourceDir, relativePath);
            var destPath = Path.Combine(_destDir, relativePath);
            
            try
            {
                if (Directory.Exists(srcPath))
                {
                    Directory.CreateDirectory(destPath);
                    
                    _logger.LogInformation($"Создан каталог: {relativePath}");
                }
                else if (File.Exists(srcPath))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(destPath)!);
                    File.Copy(srcPath, destPath, overwrite: true);
                    
                    _logger.LogInformation($"Скопирован файл: {relativePath}");
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError(ex, $"Ошибка при копировании {relativePath}");
            }
        }
    }
}