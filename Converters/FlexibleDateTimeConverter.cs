using System.Text.Json;
using System.Text.Json.Serialization;
using System.Globalization;

public class FlexibleDateTimeConverter : JsonConverter<DateTime?>
{
    private static readonly string[] DateFormats = new[]
    {
        "yyyy-MM-dd",    // 2021-09-17
        "MMM/dd/yyyy",   // Oct/28/2009
        "yyyy/MM/dd",    // fallback if API changes
        "MM/dd/yyyy",     // fallback US style
        "yyyy"
    };

    public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
            return null;

        if (reader.TokenType == JsonTokenType.String)
        {
            var str = reader.GetString();
            if (string.IsNullOrWhiteSpace(str))
                return null;

            if (DateTime.TryParseExact(str,
                                       DateFormats,
                                       CultureInfo.InvariantCulture,
                                       DateTimeStyles.None,
                                       out var date))
            {
                return date;
            }

            // fallback: try regular DateTime.Parse
            if (DateTime.TryParse(str, out date))
                return date;
        }

        throw new JsonException($"Invalid date format: {reader.GetString()}");
    }

    public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
            writer.WriteStringValue(value.Value.ToString("yyyy-MM-dd"));
        else
            writer.WriteNullValue();
    }
}
