using osu.Framework.Localisation;

namespace StarEFB.App.Localisation.Strings.Menus;

public static class ChartsStrings
{
  private const string PREFIX = @"StarEFB.App.Localisation.Strings.Menus.ChartsStrings";

  public static LocalisableString Charts { get; } = new TranslatableString(GetKey(nameof(Charts)), "Charts");

  private static string GetKey(string item)
  {
    return $"{PREFIX}:{item}";
  }
}
