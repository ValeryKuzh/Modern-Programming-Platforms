using Microsoft.Extensions.Logging.Abstractions;

namespace Task2.Tests;

[TestFixture]
public class FileCopierTests
{
    /// <summary>
    /// Копирует файлы корректно
    /// </summary>
    [Test]
    public void FileCopier_CopiesAllFiles_Test()
    {
        string src = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        string dst = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

        Directory.CreateDirectory(src);
        File.WriteAllText(Path.Combine(src, "a.txt"), "hello");
        Directory.CreateDirectory(Path.Combine(src, "sub"));
        File.WriteAllText(Path.Combine(src, "sub", "b.txt"), "world");

        var copier = new FileCopier(4, src, dst, NullLogger.Instance);
        copier.Copy();

        Assert.That(File.Exists(Path.Combine(dst, "a.txt")), Is.True);
        Assert.That(File.Exists(Path.Combine(dst, "sub", "b.txt")), Is.True);

        Directory.Delete(src, true);
        Directory.Delete(dst, true);
    }

    /// <summary>
    /// Создаёт каталоги
    /// </summary>
    [Test]
    public void FileCopier_CreatesDirectories_Test()
    {
        string src = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        string dst = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

        Directory.CreateDirectory(Path.Combine(src, "empty"));

        var copier = new FileCopier(2, src, dst, NullLogger.Instance);
        copier.Copy();

        Assert.That(Directory.Exists(Path.Combine(dst, "empty")), Is.True);

        Directory.Delete(src, true);
        Directory.Delete(dst, true);
    }
    
    /// <summary>
    /// Работает многопоточно (несколько потоков завершаются корректно)
    /// </summary>
    [Test]
    public void FileCopier_MultipleThreadsFinishCorrectly_Test()
    {
        string src = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        string dst = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

        Directory.CreateDirectory(src);

        for (int i = 0; i < 20; i++)
            File.WriteAllText(Path.Combine(src, $"file{i}.txt"), "data");

        var copier = new FileCopier(8, src, dst, NullLogger.Instance);
        copier.Copy();

        for (int i = 0; i < 20; i++)
            Assert.That(File.Exists(Path.Combine(dst, $"file{i}.txt")), Is.True);

        Directory.Delete(src, true);
        Directory.Delete(dst, true);
    }

    /// <summary>
    /// IsCoping корректно переключается
    /// </summary>
    [Test]
    public void FileCopier_IsCopingFlagWorks_Test()
    {
        string src = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        string dst = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

        Directory.CreateDirectory(src);
        File.WriteAllText(Path.Combine(src, "a.txt"), "test");

        var copier = new FileCopier(2, src, dst, NullLogger.Instance);

        Assert.That(copier.IsCoping, Is.False);

        copier.Copy();

        Assert.That(copier.IsCoping, Is.False);

        Directory.Delete(src, true);
        Directory.Delete(dst, true);
    }
}