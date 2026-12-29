using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace StarEFB.Navigation.Enum;

[JsonConverter(typeof(StringEnumConverter))]
public enum DocumentType
{
  LZC,
  TAC,
  IAP,
  NFZ,
  CDF,
  GSC,
  DOC
}
