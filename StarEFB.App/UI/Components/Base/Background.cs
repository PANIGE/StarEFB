using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Shapes;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Managers;
using StarEFB.App.Skinning;
using System;
using System.Collections.Generic;
using System.Text;

namespace StarEFB.App.UI.Components.Base;

public partial class Background : SkinnableDrawable
{
  private Box Box { get; } = new Box
  {
    RelativeSizeAxes = Axes.Both
  };

  [BackgroundDependencyLoader]
  private void Load()
  {
    RelativeSizeAxes = Axes.Both;
    AddInternal(Box);
  }

  protected override void ApplyTheme(Theme theme)
  {
    Box.FadeColour(ThemePalette.FromTheme(theme).Background, ThemeManager.THEME_UPDATE_TRANSITION, Easing.OutQuint);
  }
}
