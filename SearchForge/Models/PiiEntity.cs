using Newtonsoft.Json;

namespace SearchForge.Models
{
    public class PiiEntity
    {
        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("type")]
        public TypeEnum Type { get; set; }

        [JsonProperty("subtype")]
        public object Subtype { get; set; }

        [JsonProperty("offset")]
        public long Offset { get; set; }

        [JsonProperty("length")]
        public long Length { get; set; }

        [JsonProperty("score")]
        public double Score { get; set; }
    }

    public enum TypeEnum { Organization, PersonType };
}
