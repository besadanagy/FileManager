namespace FileManager.Api.Contracts
{
    public record UploadedManyFilesRequest
    (
        IFormFileCollection Files
        );
}
