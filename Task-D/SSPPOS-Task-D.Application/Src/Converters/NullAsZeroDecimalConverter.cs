using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SSPPOS_Task_D.Application.Src.Converters;

public sealed class NullAsZeroDecimalConverter : JsonConverter<decimal>
{
    public override bool HandleNull => true;

    public override decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType switch
        {
            JsonTokenType.Null => 0.00m,
            JsonTokenType.Number => reader.GetDecimal(),
            JsonTokenType.String => decimal.Parse(reader.GetString()!, NumberStyles.Number, CultureInfo.InvariantCulture),
            _ => throw new JsonException($"Unexpected token {reader.TokenType} when reading a decimal."),
        };

    public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options) =>
        writer.WriteNumberValue(value);
}
