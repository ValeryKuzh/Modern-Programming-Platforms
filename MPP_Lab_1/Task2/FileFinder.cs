namespace Task2;

/// <summary>
/// Получает очередь путей к файлам из целевого директория
/// </summary>
public class FileFinder
{
    private string _rootPath;

    private Queue<string> _copingPaths;
    
    /// <summary>
    /// Очередь путей для копирования
    /// </summary>
    public Queue<string> CopingPaths
    {
        get => _copingPaths;
    }
    
    /// <summary>
    /// Событие окончания поиска файлов 
    /// </summary>
    public event Action SearchCompleted;
    
    /// <param name="src">Исходная директория</param>
    public FileFinder(string src)
    {
        _rootPath = src;
        _copingPaths =  new Queue<string>();
    }

    /// <summary>
    /// Получает все пути из директория
    /// </summary>
    public void PassDirectories()
    {
        PassDirectory(_rootPath);
        SearchCompleted?.Invoke();
    }

    /// <summary>
    /// Собирает все пути в очередь
    /// </summary>
    /// <param name="currentPath">Путь к директорию</param>
    /// <exception cref="DirectoryNotFoundException">Если директорий не найден</exception>
    private void PassDirectory(string currentPath)
    {
        try
        {
            // Пустая директория
            if (!Directory.EnumerateFileSystemEntries(currentPath).Any())
            {
                lock (_copingPaths)
                {
                    _copingPaths.Enqueue(
                        Path.GetRelativePath(_rootPath, currentPath)
                    );
                }
            }

            // Файлы
            foreach (var file in Directory.GetFiles(currentPath))
            {
                lock (_copingPaths)
                {
                    _copingPaths.Enqueue(
                        Path.GetRelativePath(_rootPath, file)
                    );
                }
            }

            // Подкаталоги
            foreach (var dir in Directory.GetDirectories(currentPath))
            {
                PassDirectory(dir);
            }
        }
        catch (UnauthorizedAccessException)
        {
            // Пропускаем
        }
    }
}