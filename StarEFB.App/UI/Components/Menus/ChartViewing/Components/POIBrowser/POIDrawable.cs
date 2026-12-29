using osu.Framework.Graphics.Sprites;
using StarEFB.Navigation.Enum;
using StarEFB.Navigation.Models;

namespace StarEFB.App.UI.Components.Menus.ChartViewing.Components.POIBrowser;

public partial class POIDrawable : DocumentDrawable
{
  public POIDrawable(PointOfInterest poi) : base(poi) { }

  protected override IconUsage GetIcon()
  {
    return ((PointOfInterest)Node).PoiType switch
    {
      PoiType.Station => FontAwesome.Solid.Satellite,
      PoiType.LandingZone => FontAwesome.Solid.PlaneArrival,
      PoiType.Outpost => FontAwesome.Solid.Home,
      PoiType.District => FontAwesome.Solid.Building,
      PoiType.Settlement => FontAwesome.Solid.City,
      PoiType.DistributionCentre => FontAwesome.Solid.Warehouse,
      PoiType.UndergroundFacility => FontAwesome.Solid.Dungeon,
      PoiType.ForwardOperatingBase => FontAwesome.Solid.ShieldAlt,
      PoiType.FacilityComplex => FontAwesome.Solid.Industry,
      PoiType.FacilityFamily => FontAwesome.Solid.Cubes,
      PoiType.Facility => FontAwesome.Solid.Building,
      PoiType.Gateway => FontAwesome.Solid.Rocket,
      PoiType.Shelter => FontAwesome.Solid.Campground,
      PoiType.Lab => FontAwesome.Solid.Flask,

      _ => FontAwesome.Solid.MapMarkerAlt
    };
  }

}
