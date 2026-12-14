using Newtonsoft.Json;

namespace GlogGenerator.IgdbApi
{
    // https://api-docs.igdb.com/#release-date-status
    // This class is NOT a complete representation, it only includes properties as-needed.
    public class IgdbReleaseDateStatus : IgdbEntity
    {
        [IgdbEntityId]
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name", Required = Required.Always)]
        public string Name { get; set; }

        // Recognize release statuses which describe a state "before" full public release.
        public bool IsPreRelease()
        {
            return this.Name.Equals("Alpha", System.StringComparison.Ordinal) ||
                this.Name.Equals("Beta", System.StringComparison.Ordinal) ||
                this.Name.Equals("Early Access", System.StringComparison.Ordinal) ||
                this.Name.Equals("Advanced Access", System.StringComparison.Ordinal);
        }
    }
}
