using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace StarEFB.Navigation.Enum;

[JsonConverter(typeof(StringEnumConverter))]
public enum FolderType
{
  Moon,
  Group,
  Planet,
  Planetoid,
  System,
  LagrangePoint,
  Reference
}
