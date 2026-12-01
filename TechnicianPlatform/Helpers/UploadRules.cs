namespace TechnicianPlatform.Helpers
{
    // Server-side checks for uploaded files; the browser "accept" attribute alone can be bypassed.
    public static class UploadRules
    {
        public const long MaxBytes = 5 * 1024 * 1024; // 5 MB

        public static readonly string[] PhotoTypes = { ".jpg", ".jpeg", ".png", ".webp" };
        public static readonly string[] DocumentTypes = { ".pdf", ".jpg", ".jpeg", ".png" };

        public static bool IsValid(IFormFile? file, string[] allowedExtensions)
        {
            if (file == null || file.Length == 0 || file.Length > MaxBytes)
                return false;

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return allowedExtensions.Contains(extension);
        }

        // Stored name: random id + allowed extension only, so the user's file name never reaches the disk.
        public static string NewFileName(IFormFile file) =>
            $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName).ToLowerInvariant()}";
    }
}
