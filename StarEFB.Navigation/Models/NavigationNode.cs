using Newtonsoft.Json;

namespace StarEFB.Navigation.Models;

[JsonObject(MemberSerialization.OptIn)]
public abstract class NavigationNode
{
  [JsonProperty("id", Required = Required.Always)]
  public string Id { get; init; } = "";

  [JsonProperty("parentId", Required = Required.AllowNull)]
  public string? ParentId { get; init; }

  [JsonProperty("name", Required = Required.Always)]
  public string Name { get; init; } = "";

  [JsonProperty("nameAliases", Required = Required.Always)]
  public string[] NameAliases { get; init; } = [];

  [JsonProperty("telemetryIds", Required = Required.Always)]
  public string[] TelemetryIds { get; init; } = [];

  [JsonProperty("wikiTags", Required = Required.Always)]
  public string[] WikiTags { get; init; } = [];
}
