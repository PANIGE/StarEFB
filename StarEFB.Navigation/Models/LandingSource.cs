using Newtonsoft.Json;
using StarEFB.Navigation.Enum;

namespace StarEFB.Navigation.Models;

[JsonObject(MemberSerialization.OptIn)]
public sealed class LandingSource
{
  [JsonProperty("sourceId", Required = Required.Always)]
  public string SourceId { get; init; } = "";

  [JsonProperty("locationNames")]
  public string[] LocationNames { get; init; } = [];

  [JsonProperty("reportedPadTypesMax")]
  public LandingSize? ReportedPadTypesMax { get; init; }

  [JsonProperty("url")]
  public string? Url { get; init; }
}
