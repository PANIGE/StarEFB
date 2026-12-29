using osu.Framework.Graphics.Sprites;

namespace StarEFB.App.Constants;

internal static class FontConstants
{
  public static FontUsage DefaultLight { get; } = new FontUsage("Nunito_Light", size: 16);
  public static FontUsage Default { get; } = new FontUsage("Nunito_Regular", size: 16);
  public static FontUsage DefaultBold { get; } = new FontUsage("Nunito_Bold", size: 16);
  public static FontUsage DefaultBlack { get; } = new FontUsage("Nunito_Black", size: 16);
}
