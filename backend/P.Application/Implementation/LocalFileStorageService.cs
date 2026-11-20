using P.Application.Interfaces;

namespace P.Application.Implementation;

// Sigue el almacenamiento local de Product en ERP10.
public class LocalFileStorageService : IFileStorageService
{
    private readonly string _rootPath;

    public LocalFileStorageService(string rootPath)
    {
        _rootPath = rootPath;
        Directory.CreateDirectory(_rootPath);
    }

    public async Task SaveAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
    {
        var path = BuildPath(fileName);
        await using var file = new FileStream(path, FileMode.CreateNew);
        try
        {
            await content.CopyToAsync(file, cancellationToken);
        }
        catch
        {
            await file.DisposeAsync();
            File.Delete(path);
            throw;
        }
    }

    public void Delete(string fileName)
    {
        var path = BuildPath(fileName);
        if (File.Exists(path))
            File.Delete(path);
    }

    private string BuildPath(string fileName)
    {
        var result = Path.Combine(_rootPath, Path.GetFileName(fileName));
        return result;
    }
}
