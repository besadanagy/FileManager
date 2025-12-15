using FileManager.Api.Settings;

namespace FileManager.Api.Contracts
{
    public class UploadImageRequestValidator:AbstractValidator<UploadImageRequest>
    {
        public UploadImageRequestValidator()
        {
            RuleFor(x => x.image)
                .SetValidator(new FileSizeValidator())
                .SetValidator(new BlockedSignaturesValidator());

            RuleFor(x => x.image)
            .Must((request, context) =>
            {
                var extension = Path.GetExtension(request.image.FileName.ToLower());
                return FileSettings.allowdImagesExtensions.Contains(extension);

            }).WithMessage("extension is not allowed")
            .When(x => x.image is not null);

        }
    }
}
