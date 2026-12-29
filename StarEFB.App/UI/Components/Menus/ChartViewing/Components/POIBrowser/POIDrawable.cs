using osu.Framework.Graphics.Sprites;
using StarEFB.App.Constants;
using StarEFB.Navigation.Enum;
using StarEFB.Navigation.Models;

namespace StarEFB.App.UI.Components.Menus.ChartViewing.Components.POIBrowser;

public partial class POIDrawable : DocumentDrawable
{
  public POIDrawable(PointOfInterest poi) : base(poi) { }

  protected override IconUsage GetIcon()
  {
    return ((PointOfInterest) Node).PoiType switch
    {
      PoiType.Station => Phosphor.Duotone.Broadcast,
      PoiType.LandingZone => Phosphor.Duotone.AirplaneLanding,
      PoiType.Outpost => Phosphor.Duotone.HouseLine,
      PoiType.District => Phosphor.Duotone.Buildings,
      PoiType.Settlement => Phosphor.Duotone.City,
      PoiType.DistributionCentre => Phosphor.Duotone.Warehouse,
      PoiType.UndergroundFacility => Phosphor.Duotone.Stairs,
      PoiType.ForwardOperatingBase => Phosphor.Duotone.ShieldChevron,
      PoiType.FacilityComplex => Phosphor.Duotone.Factory,
      PoiType.FacilityFamily => Phosphor.Duotone.CirclesThreePlus,
      PoiType.Facility => Phosphor.Duotone.BuildingOffice,
      PoiType.Gateway => Phosphor.Duotone.RocketLaunch,
      PoiType.Shelter => Phosphor.Duotone.Tent,
      PoiType.Lab => Phosphor.Duotone.Flask,

      _ => Phosphor.Duotone.MapPin
    };
  }
}
