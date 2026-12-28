using osu.Framework.Graphics;
using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Containers;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Skinning;
using System;

namespace StarEFB.App.Utils;

public static class ThemeUtils
{
  /// <summary>
  /// Returns the canonical prefix used in Star Citizen entity class names.
  /// Non-manufacturer modes (including Automatic) do not have a prefix.
  /// </summary>
  public static string? ConstructorString(this Theme theme)
  {
    return theme switch
    {
      Theme.Aegis => "AEGS",
      Theme.Anvil => "ANVL",
      Theme.Argo => "ARGO",
      Theme.Banu => "BANU",
      Theme.ConsolidatedOutland => "CNOU",
      Theme.Crusader => "CRUS",
      Theme.Drake => "DRAK",
      Theme.Esperia => "ESPR",
      Theme.Gatac => "GAMA",
      Theme.GreysMarket => "GLSN",
      Theme.Greycat => "GRIN",
      Theme.Kruger => "KRIG",
      Theme.Misc => "MISC",
      Theme.Mirai => "MRAI",
      Theme.Origin => "ORIG",
      Theme.Rsi => "RSI",
      Theme.Tumbril => "TMBL",
      Theme.Vanduul => "VNCL",
      Theme.Aopoa => "XNAA",
      _ => null
    };
  }

  /// <summary>
  /// Resolves an SC entity class name (e.g. "RSI_Zeus_ES" or "Argo_MPUV")
  /// into a manufacturer theme. Returns false for unrecognised entities.
  /// </summary>
  public static bool TryGetManufacturerTheme(string? shipClassName, out Theme theme)
  {
    theme = Theme.GenericDark;
    if (string.IsNullOrWhiteSpace(shipClassName))
      return false;

    int delimiter = shipClassName.IndexOf('_');
    if (delimiter <= 0)
      return false;

    string prefix = shipClassName[..delimiter];
    switch (prefix.ToUpperInvariant())
    {
      case "AEGS":
        theme = Theme.Aegis;
        break;
      case "ANVL":
        theme = Theme.Anvil;
        break;
      case "ARGO":
        theme = Theme.Argo;
        break;
      case "BANU":
        theme = Theme.Banu;
        break;
      case "CNOU":
        theme = Theme.ConsolidatedOutland;
        break;
      case "CRUS":
        theme = Theme.Crusader;
        break;
      case "DRAK":
        theme = Theme.Drake;
        break;
      case "ESPR":
        theme = Theme.Esperia;
        break;
      case "GAMA":
        theme = Theme.Gatac;
        break;
      case "GLSN":
        theme = Theme.GreysMarket;
        break;
      case "GRIN":
        theme = Theme.Greycat;
        break;
      case "KRIG":
        theme = Theme.Kruger;
        break;
      case "MISC":
        theme = Theme.Misc;
        break;
      case "MRAI":
        theme = Theme.Mirai;
        break;
      case "ORIG":
        theme = Theme.Origin;
        break;
      case "RSI":
        theme = Theme.Rsi;
        break;
      case "TMBL":
        theme = Theme.Tumbril;
        break;
      case "VNCL":
        theme = Theme.Vanduul;
        break;
      // Both prefixes appear in the provided vehicle list for Aopoa.
      case "XIAN":
      case "XNAA":
        theme = Theme.Aopoa;
        break;
      default:
        return false;
    }

    return true;
  }

  /// <summary>
  /// Resolves the selected theme. Automatic follows the ship when known,
  /// otherwise it uses the provided fallback.
  /// </summary>
  public static Theme ResolveTheme(Theme selected, string? shipClassName, Theme fallback = Theme.GenericDark)
  {
    return selected == 
      Theme.Automatic
            ? TryGetManufacturerTheme(shipClassName, out Theme theme) 
                ? theme 
                : fallback
            : selected;
  }

  public static ThemePalette GetPalette(this Theme theme)
  {
    return ThemePalette.FromTheme(theme);
  }

  public static void TransformCornerRadiusTo(this CompositeDrawable drawable, float radius, double time, Easing easing = Easing.None)
  {
    drawable.TransformTo(nameof(drawable.CornerRadius), radius, time, easing);
  }

  public static void TransformCornerExponentTo(this CompositeDrawable drawable, float radius, double time, Easing easing = Easing.None)
  {
    drawable.TransformTo(nameof(drawable.CornerExponent), radius, time, easing);
  }

  public static void TransformBorderThicknessTo(this CompositeDrawable drawable, float radius, double time, Easing easing = Easing.None)
  {
    drawable.TransformTo(nameof(drawable.BorderThickness), radius, time, easing);
  }

  public static void TransformBorderColourTo(this CompositeDrawable drawable, ColourInfo colour, double time, Easing easing = Easing.None)
  {
    drawable.TransformTo(nameof(drawable.BorderColour), colour, time, easing);
  }
}
