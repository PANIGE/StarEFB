using Newtonsoft.Json;
using StarEFB.Navigation.Enum;

namespace StarEFB.Navigation.Models;

[JsonObject(MemberSerialization.OptIn)]
public sealed class LandingCapabilities
{
  [JsonProperty("maxLandingPadSize", Required = Required.AllowNull)]
  public LandingSize? MaxLandingPadSize { get; init; }

  [JsonProperty("maxHangarSize", Required = Required.AllowNull)]
  public LandingSize? MaxHangarSize { get; init; }

  [JsonProperty("hasLandingPad", Required = Required.AllowNull)]
  public bool? HasLandingPad { get; init; }

  [JsonProperty("hasHangar", Required = Required.AllowNull)]
  public bool? HasHangar { get; init; }

  [JsonProperty("surfaceLandingAvailable", Required = Required.AllowNull)]
  public bool? SurfaceLandingAvailable { get; init; }

  [JsonProperty("dockingAvailable", Required = Required.AllowNull)]
  public bool? DockingAvailable { get; init; }

  [JsonProperty("maxKnownSize", Required = Required.AllowNull)]
  public LandingSize? MaxKnownSize { get; init; }

  [JsonProperty("maxKnownSizeBasis", Required = Required.AllowNull)]
  public LandingSizeBasis? MaxKnownSizeBasis { get; init; }

  [JsonProperty("status", Required = Required.Always)]
  public LandingStatus Status { get; init; } = LandingStatus.Unknown;

  [JsonProperty("sources", Required = Required.Always)]
  public LandingSource[] Sources { get; init; } = [];
}
