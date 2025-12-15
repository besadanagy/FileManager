
using FileManager.Api.Entities;

namespace FileManager.Api.Services
{
    public class FileService(IWebHostEnvironment webHostEnvironment,
        ApplicationDbContext context) : IFileService
    {
        private readonly string filePath = $"{webHostEnvironment.WebRootPath}/Uploads";
        private readonly string imagePath = $"{webHostEnvironment.WebRootPath}/images";
        private readonly ApplicationDbContext context = context;

        public async Task<Guid> UploadAsync(IFormFile file, CancellationToken cancellationToken = default)
        {
            var uploadedFile =await SaveFile(file,cancellationToken);
            await context.AddAsync(uploadedFile, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            return uploadedFile.Id;
        }

        public async Task<IEnumerable<Guid>> UploadManyAsync(IFormFileCollection files, CancellationToken cancellationToken = default)
        {
            List<UploadedFile> uploadedfiles = [];
            foreach (var file in files)
            {

                var uploadedFile = await SaveFile(file, cancellationToken);
                uploadedfiles.Add(uploadedFile);
            }
            await context.AddRangeAsync(uploadedfiles, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            return uploadedfiles.Select(x=>x.Id).ToList();

        }

        public async Task UploadImageAsync(IFormFile image, CancellationToken cancellationToken = default)
        {
            var fullPath = Path.Combine(imagePath, image.FileName);
            using var stream = File.Create(fullPath);
            await image.CopyToAsync(stream, cancellationToken);
        }

        public async Task<(byte[] filecontent, string contentType, string fileName)> DownloadAsync(Guid fileId, CancellationToken cancellationToken = default)
        {
            var file =await context.Files.FindAsync(fileId);
            if (file is null)
                return ([], string.Empty, string.Empty);

            var path = Path.Combine(filePath, file.StoredFileName);
            MemoryStream memoryStream = new();
            using FileStream fileStream = new(path, FileMode.Open);
            fileStream.CopyTo(memoryStream);

            memoryStream.Position = 0;
            return (memoryStream.ToArray(), file.ContentType, file.FileName);
        }
        public async Task<(FileStream? stream, string contentType, string fileName)> StreamAsync(Guid fileId, CancellationToken cancellationToken = default)
        {
            var file = await context.Files.FindAsync(fileId);
            if (file is null)
                return (null, string.Empty, string.Empty);

            var path = Path.Combine(filePath, file.StoredFileName);

            var fileStream = File.OpenRead(path);
            return (fileStream, file.ContentType, file.FileName);
        }

        private async Task<UploadedFile> SaveFile(IFormFile file, CancellationToken cancellationToken=default)
        {
            var randomFileName = Path.GetRandomFileName();

            var uploadedFile = new UploadedFile
            {
                FileName = file.FileName,
                ContentType = file.ContentType,
                StoredFileName = randomFileName,
                FileExtension = Path.GetExtension(file.FileName)
            };

            var fullPath = Path.Combine(filePath, randomFileName);
            using var stream = File.Create(fullPath);
            await file.CopyToAsync(stream, cancellationToken);
            return uploadedFile;
        }

    }
}
