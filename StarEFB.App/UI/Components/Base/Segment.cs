using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Managers;
using StarEFB.App.Skinning;
using StarEFB.App.Utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace StarEFB.App.UI.Components.Base;

public partial class Segment : Segment<Drawable> { }

public partial class Segment<T> : SkinnableDrawable where T : Drawable
{
  public bool Raised { get; init; } = false;
  private Container<T> Content { get; } = new Container<T>
  {
    RelativeSizeAxes = Axes.Both,
    Depth = 0
  };
  private Box BackgroundBox { get; } = new Box
  {
    RelativeSizeAxes = Axes.Both,
    Depth = 1,
    Colour = Colour4.Black,
  };

  [BackgroundDependencyLoader]
  private void Load()
  {
    Masking = true;
    AddInternal(BackgroundBox);
    AddInternal(Content);
  }

  protected override void ApplyTheme(Theme theme)
  {
    ThemePalette palette = theme.GetPalette();
    this.TransformCornerRadiusTo(palette.CornerRadius, ThemeManager.THEME_UPDATE_TRANSITION, Easing.OutQuint);
    this.TransformCornerExponentTo(palette.CornerExponent, ThemeManager.THEME_UPDATE_TRANSITION, Easing.OutQuint);
    this.TransformBorderColourTo(palette.Border, ThemeManager.THEME_UPDATE_TRANSITION, Easing.OutQuint);
    this.TransformBorderThicknessTo(palette.BorderThickness, ThemeManager.THEME_UPDATE_TRANSITION, Easing.OutQuint);
    BackgroundBox.FadeColour(Raised ? palette.SurfaceElevated : palette.Surface, ThemeManager.THEME_UPDATE_TRANSITION, Easing.OutQuint);
  }
  public void Add(T drawable)
  {
    Content.Add(drawable);
  }

  public bool Remove(T drawable, bool dispose = true)
  {
    return Content.Remove(drawable, dispose);
  }

  public void Clear(bool dispose = true)
  {
    Content.Clear(dispose);
  }
}
