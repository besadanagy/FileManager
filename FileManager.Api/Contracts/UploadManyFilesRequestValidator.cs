namespace FileManager.Api.Contracts
{
    public class UploadManyFilesRequestValidator : AbstractValidator<UploadedManyFilesRequest>
    {
        public UploadManyFilesRequestValidator()
        {
            RuleForEach(x => x.Files)
           .SetValidator(new FileSizeValidator())
            .SetValidator(new BlockedSignaturesValidator());
        }
    }
}
