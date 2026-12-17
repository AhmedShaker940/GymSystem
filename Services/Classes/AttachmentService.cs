using MVC02.Services.Interfaces;

namespace MVC02.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        
        private long maxFileSizeInBytes = 5 * 1024 * 1024; // 5 MB
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };
        private readonly IWebHostEnvironment env;

        public AttachmentService(IWebHostEnvironment env)
        {
            this.env = env;
        }
        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            // 1) Check Stram Validity 
            if (fileStream == null || !fileStream.CanRead) return null;
            if (fileStream.Length == 0) return null;
            // 2) Check File Size
            if (fileStream.Length > maxFileSizeInBytes) return null;
            // 3) Check File Extension [.Jpg, .jpeg, .png]
            var Extension = Path.GetExtension(fileName).ToLower();
            if (!AllowedExtensions.Contains(Extension)|| string.IsNullOrEmpty(Extension)) return null;
            // 4) Locate the folder
            // C:\Users\M.A.S tech\source\repos\MVC02\MVC02.csproj
            var uploadFolderPath = GetFolderPath(folderName);
            //Ask App To Create Folder If Not Exist
            if (!Directory.Exists(uploadFolderPath))
                Directory.CreateDirectory(uploadFolderPath);
            // 5) Create Unique File Name
            var storedFileName = $"{Guid.NewGuid()}{Extension}";
            // 6) Create Full Path
            // C:\Users\M.A.S tech\source\repos\MVC02\MVC02\MembersPhoto\mclsrkvmlkfvm.jpg
            var fileFullPath = Path.Combine(uploadFolderPath, storedFileName);
            // 7) Copy Stream to File
            try
            {
                using var fs = new FileStream(fileFullPath, FileMode.Create, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fs, ct);
                // 8) Return Stored File Name
                return storedFileName;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }





        }
        private string GetFolderPath(string folderName)
        {
            return Path.Combine(env.ContentRootPath, folderName);
        }

        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName)|| string.IsNullOrEmpty(folderName)) return false;
           
            try
            {
                var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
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
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null ;

            var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));

            if (!File.Exists(fullPath)) return null;

            var contentType = Path.GetExtension(fileName).ToLower() switch
            {
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet"
            };
            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            return (stream, contentType);
        }
    }
}
