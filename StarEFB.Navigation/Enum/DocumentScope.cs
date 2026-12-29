using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace StarEFB.Navigation.Enum;

[JsonConverter(typeof(StringEnumConverter))]
public enum DocumentScope
{
  POI,
  Reference
}
