using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

public class TvShowDetailsDto
{
    [JsonPropertyName("tvShow")]
    public required TvShowDetails TvShowDetails { get; set; }
}

public class TvShowDetails
{
    [JsonPropertyName("id")]
    public required int Id { get; set; }

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("url")]
    public required string Url { get; set; }

    [JsonPropertyName("description")]
    public required string Description { get; set; }

    [JsonPropertyName("description_source")]
    public required string DescriptionSource { get; set; }

    [JsonPropertyName("start_date")]
    public string? StartDate { get; set; }

    [JsonPropertyName("end_date")]
    public string? EndDate { get; set; }

    [JsonPropertyName("country")]
    public required string Country { get; set; }

    [JsonPropertyName("status")]
    public required string Status { get; set; }

    [JsonPropertyName("runtime")]
    public required int Runtime { get; set; }

    [JsonPropertyName("network")]
    public required string Network { get; set; }

    [JsonPropertyName("youtube_link")]
    public required string YoutubeLink { get; set; }

    [JsonPropertyName("image_path")]
    public required string ImagePath { get; set; }

    [JsonPropertyName("image_thumbnail_path")]
    public required string ImageThumbnailPath { get; set; }

    [JsonPropertyName("rating")]
    public required string Rating { get; set; }

    [JsonPropertyName("rating_count")]
    public required int RatingCount { get; set; }

    [JsonPropertyName("genres")]
    public required List<string> Genres { get; set; }

    [JsonPropertyName("episodes")]
    public required List<Episode> Episodes { get; set; }
}

public class Episode
{
    [JsonPropertyName("season")]
    public int Season { get; set; }

    [JsonPropertyName("episode")]
    public int EpisodeNumber { get; set; }

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("air_date")]
    public required string AirDate { get; set; }
}
