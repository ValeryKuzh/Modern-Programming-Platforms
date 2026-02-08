using NUnit.Framework;
using Task2;

namespace Task2.Tests;

[TestFixture]
public class FileFinderTests
{
    /// <summary>
    /// Находит все файлы
    /// </summary>
    [Test]
    public void FileFinder_FindsAllFiles_Test()
    {
        string temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(temp);

        File.WriteAllText(Path.Combine(temp, "a.txt"), "test");
        Directory.CreateDirectory(Path.Combine(temp, "sub"));
        File.WriteAllText(Path.Combine(temp, "sub/b.txt"), "test");

        var finder = new FileFinder(temp);
        finder.PassDirectories();

        Assert.That(finder.CopingPaths.Count, Is.EqualTo(2));

        Directory.Delete(temp, true);
    }
    
    /// <summary>
    /// Находит файлы в корне
    /// </summary>
    [Test]
    public void FileFinder_FindsFilesInRoot_Test()
    {
        string root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(root);

        File.WriteAllText(Path.Combine(root, "a.txt"), "test");
        File.WriteAllText(Path.Combine(root, "b.txt"), "test");

        var finder = new FileFinder(root);
        finder.PassDirectories();

        Assert.That(finder.CopingPaths.Count, Is.EqualTo(2));

        Directory.Delete(root, true);
    }

    /// <summary>
    /// Находит файлы в подкаталогах
    /// </summary>
    [Test]
    public void FileFinder_FindsFilesInSubdirectories_Test()
    {
        string root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(root);

        Directory.CreateDirectory(Path.Combine(root, "sub"));
        File.WriteAllText(Path.Combine(root, "sub", "a.txt"), "test");

        var finder = new FileFinder(root);
        finder.PassDirectories();

        Assert.That(finder.CopingPaths.Count, Is.EqualTo(1));
        Assert.That(finder.CopingPaths.First(), Is.EqualTo(Path.Combine("sub", "a.txt")));

        Directory.Delete(root, true);
    }
    
    /// <summary>
    /// Находит пустые директории
    /// </summary>
    [Test]
    public void FileFinder_FindsEmptyDirectories_Test()
    {
        string root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(root);

        Directory.CreateDirectory(Path.Combine(root, "empty"));

        var finder = new FileFinder(root);
        finder.PassDirectories();

        Assert.That(finder.CopingPaths.Count, Is.EqualTo(1));
        Assert.That(finder.CopingPaths.First(), Is.EqualTo("empty"));

        Directory.Delete(root, true);
    }
    
    /// <summary>
    /// Событие SearchCompleted вызывается
    /// </summary>
    [Test]
    public void FileFinder_RaisesSearchCompleted_Test()
    {
        string root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(root);

        bool eventCalled = false;

        var finder = new FileFinder(root);
        finder.SearchCompleted += () => eventCalled = true;

        finder.PassDirectories();

        Assert.That(eventCalled, Is.True);

        Directory.Delete(root, true);
    }
}