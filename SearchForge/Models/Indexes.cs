using Newtonsoft.Json;

namespace SearchForge.Models
{
    public class Indexes
    {
        [JsonProperty("@search.score")]
        public long SearchScore { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("metadata_storage_content_type")]
        public string MetadataStorageContentType { get; set; }

        [JsonProperty("metadata_storage_size")]
        public long MetadataStorageSize { get; set; }

        [JsonProperty("metadata_storage_last_modified")]
        public DateTimeOffset MetadataStorageLastModified { get; set; }

        [JsonProperty("metadata_storage_content_md5")]
        public string MetadataStorageContentMd5 { get; set; }

        [JsonProperty("metadata_storage_name")]
        public string MetadataStorageName { get; set; }

        [JsonProperty("metadata_storage_path")]
        public string MetadataStoragePath { get; set; }

        [JsonProperty("metadata_storage_file_extension")]
        public string MetadataStorageFileExtension { get; set; }

        [JsonProperty("metadata_content_type")]
        public string MetadataContentType { get; set; }

        [JsonProperty("metadata_language")]
        public string MetadataLanguage { get; set; }

        [JsonProperty("metadata_title")]
        public string MetadataTitle { get; set; }

        [JsonProperty("metadata_creation_date")]
        public DateTimeOffset MetadataCreationDate { get; set; }

        [JsonProperty("people")]
        public object[] People { get; set; }

        [JsonProperty("organizations")]
        public string[] Organizations { get; set; }

        [JsonProperty("locations")]
        public string[] Locations { get; set; }

        [JsonProperty("keyphrases")]
        public string[] Keyphrases { get; set; }

        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("translated_text")]
        public string TranslatedText { get; set; }

        [JsonProperty("masked_text")]
        public string MaskedText { get; set; }

        [JsonProperty("merged_content")]
        public string MergedContent { get; set; }

        [JsonProperty("text")]
        public object[] Text { get; set; }

        [JsonProperty("layoutText")]
        public object[] LayoutText { get; set; }

        [JsonProperty("imageTags")]
        public object[] ImageTags { get; set; }

        [JsonProperty("imageCaption")]
        public object[] ImageCaption { get; set; }

        [JsonProperty("pii_entities")]
        public PiiEntity[] PiiEntities { get; set; }
    }
}
