namespace FileManager.Api.Entities
{
    public sealed class UploadedFile
    {
        public Guid Id { set; get; }=Guid.CreateVersion7();
        public string FileName { get; set; } = string.Empty;
        public string StoredFileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public string FileExtension { get; set; } = string.Empty; 
    }
}
