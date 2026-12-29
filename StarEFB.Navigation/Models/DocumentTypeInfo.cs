using Newtonsoft.Json;

namespace StarEFB.Navigation.Models;

[JsonObject(MemberSerialization.OptIn)]
public sealed class DocumentTypeInfo
{
  [JsonProperty("name", Required = Required.Always)]
  public string Name { get; init; } = "";

  [JsonProperty("badge", Required = Required.Always)]
  public string Badge { get; init; } = "";
}
