using osu.Framework.Graphics;
using osuTK.Graphics;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Managers;
using StarEFB.App.Skinning.Generic;
using StarEFB.App.Utils;
using System;
using System.Threading;

namespace StarEFB.App.Skinning;

public abstract class ThemePalette
{
  // Backgrounds
  public abstract Colour4 Background { get; }
  public abstract Colour4 Surface { get; }
  public abstract Colour4 SurfaceElevated { get; }
  public abstract Colour4 SurfaceHovered { get; }

  // Typography
  public abstract Colour4 Text { get; }
  public abstract Colour4 TextMuted { get; }
  public abstract Colour4 TextDisabled { get; }

  // Identity
  public abstract Colour4 Primary { get; }
  public abstract Colour4 PrimaryText { get; }

  // Structure
  public abstract Colour4 Border { get; }
  public abstract Colour4 BorderFocused { get; }

  // System states
  public virtual Colour4 Success => Colour4.FromHex("#64C8A0");
  public virtual Colour4 Warning => Colour4.FromHex("#FFB454");
  public virtual Colour4 Danger => Colour4.FromHex("#F47777");
  public virtual Colour4 Info => Colour4.FromHex("#6BB9EA");

  // Geometry
  public virtual float CornerRadius => 6;
  public virtual float CornerExponent => 2;
  public virtual float BorderThickness => 1;

  public static ThemePalette FromTheme(Theme theme)
  {
    return theme switch
    {
      Theme.GenericDark => GenericDarkPalette.Instance,

      Theme.Automatic => throw new ArgumentException(
          "Automatic must be resolved before requesting a palette.",
          nameof(theme)),

      _ => throw new ArgumentOutOfRangeException(nameof(theme), theme, null)
    };
  }
}