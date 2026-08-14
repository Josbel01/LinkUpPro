using Microsoft.AspNetCore.Hosting;

namespace LinkUpPro.Helpers
{
    public static class FileManager
    {
        private static IWebHostEnvironment? _env;

        public static void Configure(IWebHostEnvironment env)
        {
            _env = env;
        }

        public static async Task<string?> UploadAsync(
            IFormFile? file,
            string id,
            string folderName,
            bool isEditMode = false,
            string? imagePath = "")
        {
            if (isEditMode && file == null)
                return imagePath;

            if (file == null)
                return string.Empty;

            string wwwroot = _env?.WebRootPath
                ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            string basePath = $"Images/{folderName}/{id}";
            string path = Path.Combine(wwwroot, "Images", folderName, id);

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            Guid guid = Guid.NewGuid();
            FileInfo fileInfo = new(file.FileName);
            string fileName = guid + fileInfo.Extension;
            string fullFilePath = Path.Combine(path, fileName);

            using (var stream = new FileStream(
                fullFilePath, FileMode.Create, FileAccess.Write,
                FileShare.None, 4096, useAsync: true))
            {
                await file.CopyToAsync(stream);
            }

            if (isEditMode && !string.IsNullOrWhiteSpace(imagePath))
            {
                try
                {
                    string oldFullPath = Path.Combine(
                        wwwroot,
                        imagePath.TrimStart('/')
                                 .Replace('/', Path.DirectorySeparatorChar));

                    if (File.Exists(oldFullPath))
                        File.Delete(oldFullPath);
                }
                catch { }
            }

            return $"{basePath}/{fileName}";
        }

        public static bool Delete(string id, string folderName)
        {
            string wwwroot = _env?.WebRootPath
                ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            string path = Path.Combine(wwwroot, "Images", folderName, id);

            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
                return true;
            }
            return false;
        }
    }
}