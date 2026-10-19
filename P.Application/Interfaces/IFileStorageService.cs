namespace P.Application.Interfaces;

public interface IFileStorageService
{
    Task SaveAsync(Stream content, string fileName, CancellationToken cancellationToken = default);

    void Delete(string fileName);
}
