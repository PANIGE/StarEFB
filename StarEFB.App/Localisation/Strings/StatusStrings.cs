using osu.Framework.Localisation;

namespace StarEFB.App.Localisation.Strings;

public static class StatusStrings
{
  private const string PREFIX = @"StarEFB.App.Localisation.Strings.StatusStrings";

  public static LocalisableString Connected { get; } = new TranslatableString(GetKey(nameof(Connected)), "Connected");
  public static LocalisableString Connecting { get; } = new TranslatableString(GetKey(nameof(Connecting)), "Connecting...");
  public static LocalisableString Disconnected { get; } = new TranslatableString(GetKey(nameof(Disconnected)), "Disconnected");
  public static LocalisableString Reconnecting { get; } = new TranslatableString(GetKey(nameof(Reconnecting)), "Reconnecting...");

  private static string GetKey(string item)
  {
    return $"{PREFIX}:{item}";
  }
}
