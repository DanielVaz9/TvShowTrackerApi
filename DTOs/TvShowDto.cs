using System.Text.Json.Serialization;

public class TvShowDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonConverter(typeof(FlexibleDateTimeConverter))]
    [JsonPropertyName("start_date")]
    public DateTime? StartDate { get; set; }

    [JsonConverter(typeof(FlexibleDateTimeConverter))]
    [JsonPropertyName("end_date")]
    public DateTime? EndDate { get; set; }

    [JsonPropertyName("country")]
    public required string? Country { get; set; }

    [JsonPropertyName("network")]
    public required string? Network { get; set; }

    [JsonPropertyName("status")]
    public required string Status { get; set; }

    [JsonPropertyName("image_thumbnail_path")]
    public required string? ImageThumbnailPath { get; set; }

    
    public List<string> Genres { get; set; } = new();
}