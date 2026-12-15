using GymManagementSystem.Services.Interfaces;

namespace GymManagementSystem.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long maxFileSize = 5 * 1024 * 1024;
        private static readonly string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
        private readonly IWebHostEnvironment environment;
        public AttachmentService(IWebHostEnvironment environment)
        {
            this.environment = environment;
        }

        private string GetFolderPath(string folderName)
        {
            return Path.Combine(environment.ContentRootPath, folderName);
        }
        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            // 1) Check The Stream
            if (fileStream is null || !fileStream.CanRead) return null;
            if (fileStream.Length == 0) return null;
            // 2) Check File Size
            if (fileStream.Length > maxFileSize) return null;
            // 3) Check The Extension
            var extension = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(extension) || !allowedExtensions.Contains(extension)) return null;
            // 4) Locate The Folder
            var uploadFolderPath = GetFolderPath(folderName);
            Directory.CreateDirectory(uploadFolderPath);
            // 5) Make the name unique — Guid + the original extension
            var storedFileName = $"{Guid.NewGuid}{extension}";
            // 6) Build the full file path — folder + the new name
            var fullFilePath = Path.Combine(uploadFolderPath, storedFileName);
            try
            {
                // 7) Copy the file — into a new FileStream on the disk
                using var newFileStream = new FileStream(fullFilePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fileStream, ct);

                return storedFileName;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;

            try
            {
                var fullPath = Path.Combine(Path.GetFullPath(folderName), Path.GetFileName(fileName));
                if (!File.Exists(fullPath)) return false;

                File.Delete(fullPath);
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
        public (Stream stream, string ContentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;
            var fullPath = Path.Combine(Path.GetFullPath(folderName), Path.GetFileName(fileName));
            if (!File.Exists(fullPath)) return null;

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);

            var contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
            {
                ".jpg" or "jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet"
            };

            return (stream, contentType);
        }
    }
}
