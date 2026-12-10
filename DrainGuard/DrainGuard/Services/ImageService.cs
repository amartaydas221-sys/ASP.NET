namespace DrainGuard.Services
{
    public record ImageSaveResult(bool Success, string? RelativePath, string? ErrorMessage);

    public interface IImageService
    {
        Task<ImageSaveResult> SaveImageAsync(IFormFile file, string subfolder);
        bool IsValidImageFile(IFormFile file, out string errorMessage);
    }

    public class ImageService : IImageService
    {
        private readonly IWebHostEnvironment _env;
        private readonly long _maxBytes;
        private readonly HashSet<string> _allowedExtensions;

        public ImageService(IWebHostEnvironment env, IConfiguration configuration)
        {
            _env = env;
            _maxBytes = configuration.GetValue<long?>("UploadSettings:MaxFileSizeBytes") ?? (5 * 1024 * 1024);
            var configuredExts = configuration.GetSection("UploadSettings:AllowedExtensions").Get<string[]>();
            _allowedExtensions = configuredExts is { Length: > 0 }
                ? new HashSet<string>(configuredExts, StringComparer.OrdinalIgnoreCase)
                : new HashSet<string>(new[] { ".jpg", ".jpeg", ".png", ".webp" }, StringComparer.OrdinalIgnoreCase);
        }

        public bool IsValidImageFile(IFormFile file, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (file == null || file.Length == 0)
            {
                errorMessage = "Empty file uploaded.";
                return false;
            }

            if (file.Length > _maxBytes)
            {
                errorMessage = $"File '{file.FileName}' exceeds the maximum allowed size of {_maxBytes / (1024 * 1024)} MB.";
                return false;
            }

            var ext = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(ext) || !_allowedExtensions.Contains(ext))
            {
                errorMessage = $"File type '{ext}' is not supported. Allowed types: {string.Join(", ", _allowedExtensions)}.";
                return false;
            }

            if (!HasValidImageSignature(file, ext))
            {
                errorMessage = $"File '{file.FileName}' content does not match a valid image header.";
                return false;
            }

            return true;
        }

        public async Task<ImageSaveResult> SaveImageAsync(IFormFile file, string subfolder)
        {
            if (!IsValidImageFile(file, out var error))
            {
                return new ImageSaveResult(false, null, error);
            }

            string cleanSubfolder = subfolder.Trim('/', '\\').Replace("..", string.Empty);
            string targetDir = Path.Combine(_env.WebRootPath, "uploads", cleanSubfolder);
            Directory.CreateDirectory(targetDir);

            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            string safeFileName = $"{Guid.NewGuid():N}{ext}";
            string fullPath = Path.Combine(targetDir, safeFileName);

            await using var stream = new FileStream(fullPath, FileMode.CreateNew);
            await file.CopyToAsync(stream);

            string relativeUrl = $"/uploads/{cleanSubfolder}/{safeFileName}";
            return new ImageSaveResult(true, relativeUrl, null);
        }

        private static bool HasValidImageSignature(IFormFile file, string ext)
        {
            byte[] header = new byte[12];
            using var stream = file.OpenReadStream();
            int read = stream.Read(header, 0, header.Length);
            if (read < 4) return false;

            return ext.ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
                ".png" => header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47,
                ".webp" => read >= 12 &&
                           header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                           header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50,
                _ => false
            };
        }
    }
}
