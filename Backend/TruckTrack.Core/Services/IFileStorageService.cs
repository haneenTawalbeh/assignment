namespace TruckTrack.Core.Services
{
    public interface IFileStorageService
    {
        // Validates and saves an image under wwwroot/uploads/{folder}; returns its public URL.
        Task<string> SaveFileAsync(
            Stream content, string fileName, long length, string folder, CancellationToken ct = default);

        // Deletes a file previously saved by SaveFileAsync, using its public URL.
        Task DeleteFileAsync(string? fileUrl, CancellationToken ct = default);
    }
}