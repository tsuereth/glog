using Newtonsoft.Json;

namespace GlogGenerator.IgdbApi
{
    // https://api-docs.igdb.com/#release-date
    // This class is NOT a complete representation, it only includes properties as-needed.
    public class IgdbReleaseDate : IgdbEntity
    {
        // NOTE: Some release date entries are "TBD" i.e. there is no actual date!
        [JsonProperty("date")]
        public long DateTimestamp { get; set; } = 0;

        [JsonProperty("game")]
        public int GameId { get; set; } = IgdbGame.IdNotFound;

        [JsonProperty("human")]
        public string DateHumanReadable { get; set; }

        [IgdbEntityId]
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("platform")]
        public int PlatformId { get; set; } = IgdbPlatform.IdNotFound;

        // NOTE: Some release dates entries don't specify a detailed release status.
        // If the date itself is valid, assume a reasonable release status by default.
        [JsonProperty("status")]
        public int StatusId { get; set; } = IgdbReleaseDateStatus.IdNotFound;

        public bool IsDateValid()
        {
            return this.DateTimestamp != 0;
        }
    }
}
