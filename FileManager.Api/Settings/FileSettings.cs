namespace FileManager.Api.Settings
{
    public static class FileSettings
    {
        public const int MaxFileSizeInMB = 1;
        public const int MaxFileSizeInBytes = MaxFileSizeInMB * 1024 * 1024;
        public static string[] BlockedSignatures = ["4d-5a","2f-2a","d0-cf"];
        public static string[] allowdImagesExtensions = [".jpg",".jpeg",".png"];
    }
}
