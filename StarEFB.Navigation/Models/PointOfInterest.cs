using Newtonsoft.Json;
using StarEFB.Navigation.Enum;

namespace StarEFB.Navigation.Models;

[JsonObject(MemberSerialization.OptIn)]
public sealed class PointOfInterest : NavigationNode
{
  [JsonProperty("poiType", Required = Required.Always)]
  public PoiType PoiType { get; init; }

  [JsonProperty("deltaFacilityId", Required = Required.AllowNull)]
  public string? DeltaFacilityId { get; init; }

  [JsonProperty("landing", Required = Required.Always)]
  public LandingCapabilities Landing { get; init; } = new();

  [JsonProperty("documentIds", Required = Required.Always)]
  public string[] DocumentIds { get; init; } = [];

  [JsonProperty("availableDocumentTypes", Required = Required.Always)]
  public DocumentType[] AvailableDocumentTypes { get; init; } = [];

  [JsonProperty("reviewNote")]
  public string? ReviewNote { get; init; }

  [JsonProperty("familyMemberNames")]
  public string[]? FamilyMemberNames { get; init; }
}
