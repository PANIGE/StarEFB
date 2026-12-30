using osu.Framework.Graphics.Sprites;
using StarEFB.App.Constants;
using StarEFB.App.Utils;
using StarEFB.Navigation.Enum;
using StarEFB.Navigation.Models;

namespace StarEFB.App.UI.Components.Menus.ChartViewing.Components.POIBrowser;

public partial class POIDrawable : DocumentDrawable
{
  public POIDrawable(PointOfInterest poi) : base(poi) { }

  protected override IconUsage GetIcon()
  {
    return ChartUtils.GetPOIIcon(((PointOfInterest) Node).PoiType);
  }

  
}
