

using System.Buffers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DemoJsonConverterWarning.Net8.Converters;

internal sealed class StringToLongJsonConverter : JsonConverter<long>
{
    public override long Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {

        var value = reader.ValueSpan.ToArray();

        return Convert.ToInt64(Encoding.UTF8.GetString(value));
    }

    public override void Write(Utf8JsonWriter writer, long value, JsonSerializerOptions options) =>
        writer.WriteNumberValue(value);
}