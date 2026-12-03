using System.Text.Json.Serialization;
using DemoJsonConverterWarning.Net10.Converters;

namespace DemoJsonConverterWarning.Net10;

public class People
{
    [JsonConverter(typeof(StringToLongJsonConverter))]
    public long Identify { get; set; }
    public string Name { get; set; } = default!;
    public string Address { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
}

