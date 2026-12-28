using osu.Framework.Allocation;
using osu.Framework.Graphics.Containers;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Managers;
using System;
using System.Collections.Generic;
using System.Text;

namespace StarEFB.App.UI.Components.Base;

public abstract partial class SkinnableDrawable : CompositeDrawable
{
  [Resolved]
  private ThemeManager ThemeManager { get; set; } = null!;

  protected Theme CurrentTheme => ThemeManager.CurrentTheme;

  [BackgroundDependencyLoader]
  private void Load()
  {
    ThemeManager.ThemeChanged += OnThemeChanged;
  }

  protected override void LoadComplete()
  {
    base.LoadComplete();

    ApplyTheme(CurrentTheme);
  }

  private void OnThemeChanged(Theme theme)
  {
    ApplyTheme(theme);
  }

  protected abstract void ApplyTheme(Theme theme);

  protected override void Dispose(bool isDisposing)
  {
    if (isDisposing && ThemeManager != null)
      ThemeManager.ThemeChanged -= OnThemeChanged;

    base.Dispose(isDisposing);
  }
}