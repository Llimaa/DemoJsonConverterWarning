using System.Text.Json.Serialization;
using DemoJsonConverterWarning.Net8.Converters;

namespace DemoJsonConverterWarning.Net8;

public class People
{
    [JsonConverter(typeof(StringToLongJsonConverter))]
    public long Identify { get; set; }
    public string Name { get; set; } = default!;
    public string Address { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
}

