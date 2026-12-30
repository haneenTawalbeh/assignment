using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.Services;

namespace TruckTrack.Infra.ExternalServices
{
    public class FileStorageService : IFileStorageService
    {
        private const long MaxSizeBytes = 5 * 1024 * 1024; // 5 MB
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
        private static readonly string[] AllowedFolders = ["pod", "profiles", "trucks"];

        private static readonly string UploadsRoot =
            Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

        public async Task<string> SaveFileAsync(
            Stream content, string fileName, long length, string folder, CancellationToken ct = default)
        {
            // Programmer error, not a user error: folder comes from our code only.
            if (!AllowedFolders.Contains(folder))
                throw new ArgumentException("Unknown upload folder.", nameof(folder));

            // 1. Size, 2. extension, 3. real content (magic bytes) - all BEFORE touching the disk.
            if (length == 0 || length > MaxSizeBytes)
                throw new InvalidFileException("Image must not be empty and must not exceed 5 MB.");

            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                throw new InvalidFileException("Only jpg, jpeg, png and webp are allowed.");

            var header = new byte[12];
            var read = await content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, ct);
            if (!HasValidSignature(header.AsSpan(0, read), extension))
                throw new InvalidFileException("File content does not match its extension.");

            var directory = Path.Combine(UploadsRoot, folder);
            Directory.CreateDirectory(directory);

            var name = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(directory, name);

            try
            {
                await using (var file = new FileStream(
                    filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous))
                {
                    await file.WriteAsync(header.AsMemory(0, read), ct); // bytes already consumed

                    long totalBytes = read;
                    var buffer = new byte[81920];
                    int bytesRead;

                    while ((bytesRead = await content.ReadAsync(buffer.AsMemory(), ct)) > 0)
                    {
                        totalBytes += bytesRead;

                        if (totalBytes > MaxSizeBytes)
                            throw new InvalidFileException("Image must not exceed 5 MB.");

                        await file.WriteAsync(buffer.AsMemory(0, bytesRead), ct);
                    }

                    if (totalBytes != length)
                        throw new InvalidFileException("Uploaded file size does not match.");
                }

                return $"/uploads/{folder}/{name}";
            }
            catch
            {
                if (File.Exists(filePath)) File.Delete(filePath);
                throw;
            }
        }

        public Task DeleteFileAsync(string? fileUrl, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(fileUrl)) return Task.CompletedTask;

            // "/uploads/pod/xxx.jpg" -> {project}/wwwroot/uploads/pod/xxx.jpg
            var uploadsRoot = Path.GetFullPath(UploadsRoot);
            var relativePath = fileUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.GetFullPath(
                Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath));

            var rootWithSeparator = uploadsRoot.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;

            // Only delete files that are really inside wwwroot/uploads (blocks ../ tricks).
            if (fullPath.StartsWith(rootWithSeparator, StringComparison.OrdinalIgnoreCase)
                && File.Exists(fullPath))
            {
                ct.ThrowIfCancellationRequested();
                File.Delete(fullPath);
            }

            return Task.CompletedTask;
        }

        private static bool HasValidSignature(ReadOnlySpan<byte> h, string ext) => ext switch
        {
            ".jpg" or ".jpeg" => h.Length >= 3 && h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF,
            ".png" => h.Length >= 4 && h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47,
            ".webp" => h.Length >= 12 && h[..4].SequenceEqual("RIFF"u8) && h[8..12].SequenceEqual("WEBP"u8),
            _ => false
        };
    }
}