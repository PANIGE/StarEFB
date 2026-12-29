using Newtonsoft.Json;
using StarEFB.Navigation.Enum;

namespace StarEFB.Navigation.Models;

[JsonObject(MemberSerialization.OptIn)]
public sealed class NavigationDocument
{
  [JsonProperty("id", Required = Required.Always)]
  public string Id { get; init; } = "";

  [JsonProperty("ownerId", Required = Required.Always)]
  public string OwnerId { get; init; } = "";

  [JsonProperty("scope", Required = Required.Always)]
  public DocumentScope Scope { get; init; }

  [JsonProperty("type", Required = Required.Always)]
  public DocumentType Type { get; init; }

  [JsonProperty("variant", Required = Required.AllowNull)]
  public string? Variant { get; init; }

  [JsonProperty("title", Required = Required.Always)]
  public string Title { get; init; } = "";

  [JsonProperty("pages", Required = Required.Always)]
  public DocumentPage[] Pages { get; init; } = [];
}
