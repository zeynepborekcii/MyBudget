using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace MyBudget.Application.Interfaces.Services;

public interface IFileStorageService
{
    Task<string> SaveFileAsync(Stream content, string extension, CancellationToken cancellationToken);
    Task<Stream?> GetFileStreamAsync(string fileName, CancellationToken cancellationToken);
    Task DeleteFileAsync(string fileName, CancellationToken cancellationToken);
}
