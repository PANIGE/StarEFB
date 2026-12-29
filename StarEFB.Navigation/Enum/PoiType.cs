using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace StarEFB.Navigation.Enum;

[JsonConverter(typeof(StringEnumConverter))]
public enum PoiType
{
  District,
  DistributionCentre,
  UndergroundFacility,
  Outpost,
  Shelter,
  LandingZone,
  ForwardOperatingBase,
  Lab,
  FacilityComplex,
  Settlement,
  FacilityFamily,
  Gateway,
  Facility,
  Station
}
