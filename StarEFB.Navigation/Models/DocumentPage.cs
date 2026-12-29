using Newtonsoft.Json;

namespace StarEFB.Navigation.Models;

[JsonObject(MemberSerialization.OptIn)]
public sealed class DocumentPage
{
  [JsonProperty("number", Required = Required.Always)]
  public int Number { get; init; }

  [JsonProperty("resourcePath", Required = Required.Always)]
  public string ResourcePath { get; init; } = "";
}
