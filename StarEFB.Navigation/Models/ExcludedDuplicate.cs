using Newtonsoft.Json;

namespace StarEFB.Navigation.Models;

[JsonObject(MemberSerialization.OptIn)]
public sealed class ExcludedDuplicate
{
  [JsonProperty("path", Required = Required.Always)]
  public string Path { get; init; } = "";

  [JsonProperty("duplicateOf", Required = Required.Always)]
  public string DuplicateOf { get; init; } = "";

  [JsonProperty("reason", Required = Required.Always)]
  public string Reason { get; init; } = "";
}
