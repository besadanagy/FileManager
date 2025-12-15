
namespace FileManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilesController(IFileService fileService) : ControllerBase
    {
        private readonly IFileService fileService = fileService;
        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] UploadFileRequest request, CancellationToken cancellationToken)
        {
            var fileId = await fileService.UploadAsync(request.File, cancellationToken);
            return CreatedAtAction(nameof(download),new { id =fileId },fileId);
        }
        [HttpPost("upload-many")]
        public async Task<IActionResult> UploadMany([FromForm] UploadedManyFilesRequest request, CancellationToken cancellationToken)
        {
            var filesIds = await fileService.UploadManyAsync(request.Files, cancellationToken);
            return CreatedAtAction(nameof(download), new { id = filesIds }, filesIds);

            //return Ok(filesIds);
        }
        [HttpPost("upload-image")]
        public async Task<IActionResult> Uploadimage([FromForm] UploadImageRequest request, CancellationToken cancellationToken)
        {
            await fileService.UploadImageAsync(request.image, cancellationToken);
            return Ok();
        }
        [HttpGet("download/{id}")]
        public async Task<IActionResult> download(Guid id, CancellationToken cancellationToken)
        {
            var (filecontent, contentType, fileName) = await fileService.DownloadAsync(id, cancellationToken);
            return filecontent is [] ?
                NotFound()
                : File(filecontent, contentType, fileName);
        }
        [HttpGet("stream/{id}")]
        public async Task<IActionResult> stream(Guid id, CancellationToken cancellationToken)
        {
            var (fileStream, contentType, fileName) = await fileService.StreamAsync(id, cancellationToken);
            return fileStream is null ?
                NotFound()
                : File(fileStream, contentType, fileName,true);
        }
    }
}