using osu.Framework.Graphics;
using osuTK.Graphics;

namespace StarEFB.App.Skinning.Generic;

public sealed class GenericDarkPalette : ThemePalette
{
  public static GenericDarkPalette Instance { get; } = new();

  private GenericDarkPalette()
  {
  }

  // Backgrounds
  public override Colour4 Background => Colour4.FromHex("#101820");
  public override Colour4 Surface => Colour4.FromHex("#1B2833");
  public override Colour4 SurfaceElevated => Colour4.FromHex("#263744");
  public override Colour4 SurfaceHovered => Colour4.FromHex("#304656");

  // Typography
  public override Colour4 Text => Colour4.FromHex("#E8F0F5");
  public override Colour4 TextMuted => Colour4.FromHex("#9CAEBB");
  public override Colour4 TextDisabled => Colour4.FromHex("#637785");

  // Identity
  public override Colour4 Primary => Colour4.FromHex("#65BCE8");
  public override Colour4 PrimaryText => Colour4.FromHex("#09151D");

  // Structure
  public override Colour4 Border => Colour4.FromHex("#405361");
  public override Colour4 BorderFocused => Colour4.FromHex("#65BCE8");
}