using System.Text.Json.Serialization;

public class TvShowApiResponse
    {
        [JsonPropertyName("tv_shows")]
        public required List<TvShowDto> TvShows { get; set; }
    }