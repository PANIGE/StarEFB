using osu.Framework.Localisation;
using System;
using System.Collections.Generic;
using System.Text;
using StarEFB.App.Enums.Skinning;

namespace StarEFB.App.Localisation.Strings.Menus;

public static class SettingsStrings
{
  private const string PREFIX = @"StarEFB.App.Localisation.Strings.Menus.SettingsStrings";

  public static LocalisableString SettingsTitle { get; } = new TranslatableString(GetKey(nameof(SettingsTitle)), "Settings");
  public static LocalisableString TelemetryKey { get; } = new TranslatableString(GetKey(nameof(TelemetryKey)), "Telemetry Key");
  public static LocalisableString TelemetryKeyTutorial { get; } = new TranslatableString(GetKey(nameof(TelemetryKeyTutorial)), "Obtain the three-word passphrase from the Star Citizen settings. Make sure telemetry is enabled.");

  public static LocalisableString TelemetrySection { get; } = new TranslatableString(GetKey(nameof(TelemetrySection)), "Telemetry");
  public static LocalisableString AppearanceSection { get; } = new TranslatableString(GetKey(nameof(AppearanceSection)), "Appearance");
  public static LocalisableString GenericSkin { get; } = new TranslatableString(GetKey(nameof(GenericSkin)), "Default skin");
  public static LocalisableString GenericSkinTutorial { get; } = new TranslatableString(GetKey(nameof(GenericSkinTutorial)), "Used when no ship-specific skin is available.");
  public static LocalisableString Skin { get; } = new TranslatableString(GetKey(nameof(Skin)), "Manual skin");
  public static LocalisableString OverrideAutomaticSkin { get; } = new TranslatableString(GetKey(nameof(OverrideAutomaticSkin)), "Override automatic skin selection");
  public static LocalisableString AutomaticSkinTutorial { get; } = new TranslatableString(GetKey(nameof(AutomaticSkinTutorial)), "Automatically match the interface to your current ship manufacturer when the override is disabled.");

  public static LocalisableString ThemeName(GenericTheme theme)
  {
    return new TranslatableString(GetKey($"GenericTheme.{theme}"), theme switch
    {
      GenericTheme.HighContrast => "High contrast",
      _ => theme.ToString(),
    });
  }

  public static LocalisableString ThemeName(Theme theme)
  {
    return new TranslatableString(GetKey($"Theme.{theme}"), theme switch
    {
      Theme.GenericLight => "Generic light",
      Theme.GenericDark => "Generic dark",
      Theme.GenericHighContrast => "Generic high contrast",
      Theme.Misc => "MISC",
      Theme.Rsi => "RSI",
      Theme.ConsolidatedOutland => "Consolidated Outland",
      Theme.GreysMarket => "Grey's Market",
      _ => theme.ToString(),
    });
  }

  private static string GetKey(string item)
  {
    return $"{PREFIX}:{item}";
  }
}
