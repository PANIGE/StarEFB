using osu.Framework.Localisation;

namespace StarEFB.App.Localisation.Strings;

public static class GlobalStrings
{
  private const string PREFIX = @"StarEFB.App.Localisation.Strings.GlobalStrings";

  public static LocalisableString Unknown { get; } = new TranslatableString(GetKey(nameof(Unknown)), "Unknown");

  private static string GetKey(string item)
  {
    return $"{PREFIX}:{item}";
  }
}
