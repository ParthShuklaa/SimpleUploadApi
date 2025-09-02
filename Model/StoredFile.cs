namespace SimpleUploadApi.Model
{
    public class StoredFile
    {
        public string? FileName { get; set; }
        public long Size { get; set; }
        public string? ContentType { get; set; }

        public string? FilePath { get; set; }
        public byte[]? Content { get; set; }
        // File content as byte array so that it can be easily stored in a database
        // and can be later retrieved
        public DateTime UploadedAt { get; set; }
    }
}