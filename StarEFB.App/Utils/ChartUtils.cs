using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Sprites;
using StarEFB.App.Constants;
using StarEFB.Navigation.Enum;
using StarEFB.Navigation.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StarEFB.App.Utils;

public static class ChartUtils
{
  public static ColourInfo GetBadgeColor(DocumentType type)
  {
    return type switch
    {
      DocumentType.LZC => Colour4.FromHex("#10B981"), // Emerald Green - Safe landing / Go
      DocumentType.TAC => Colour4.FromHex("#0EA5E9"), // Sky Blue - Airspace / Navigation
      DocumentType.IAP => Colour4.FromHex("#8B5CF6"), // Violet - Technical instrument procedures
      DocumentType.NFZ => Colour4.FromHex("#EF4444"), // Crimson Red - Danger / Restricted
      DocumentType.CDF => Colour4.FromHex("#F59E0B"), // Amber Gold - Caution / Civilian zones
      DocumentType.GSC => Colour4.FromHex("#14B8A6"), // Teal - Infrastructure / Ground objects
      DocumentType.DOC => Colour4.FromHex("#64748B"), // Slate Grey - Neutral reference material
      _ => Colour4.FromHex("#64748B"),
    };
  }

  public static IconUsage GetPOIIcon(PoiType type)
  {
    return type switch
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

  public static int GetDocumentPriority(DocumentType type)
  {
    return type switch
    {
      DocumentType.IAP => 0,
      DocumentType.LZC => 1,
      DocumentType.NFZ => 2,
      DocumentType.TAC => 3,
      DocumentType.CDF => 4,
      DocumentType.GSC => 5,
      DocumentType.DOC => 6,
      _ => 999
    };
  }

  public static string GetShortDocumentTitle(NavigationDocument document)
  {
    if (!string.IsNullOrWhiteSpace(document.Variant))
      return document.Variant.Replace('_', ' ');

    return document.Title;
  }
}
