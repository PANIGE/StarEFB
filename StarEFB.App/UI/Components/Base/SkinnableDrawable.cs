using StarEFB.App.Enums.Skinning;
using StarEFB.App.Managers.System;
using System;
using System.Collections.Generic;

namespace StarEFB.App.UI.Components.Base;

public abstract partial class SkinnableDrawable : CompositeDrawable
{
  [Resolved]
  private ThemeManager ThemeManager { get; set; } = null!;

  protected Theme CurrentTheme => ThemeManager.CurrentTheme;

  private List<Action<Theme>> SkinningActions { get; } = new();

  protected override void LoadComplete()
  {
    base.LoadComplete();
    ThemeManager.ThemeChanged += OnThemeChanged;
    OnThemeChanged(CurrentTheme);
  }

  protected void OnThemeChanged(Theme theme)
  {
    ApplyTheme(theme);
    foreach (Action<Theme> action in SkinningActions)
    {
      action.Invoke(theme);
    }
  }

  protected void AddSkinningAction(Action<Theme> @delegate)
  {
    SkinningActions.Add(@delegate);
  }

  protected void ClearSkinningActions()
  {
    SkinningActions.Clear();
  }

  protected virtual void ApplyTheme(Theme theme)
  {

  }

  protected override void Dispose(bool isDisposing)
  {
    if (isDisposing && ThemeManager != null)
      ThemeManager.ThemeChanged -= OnThemeChanged;

    base.Dispose(isDisposing);
  }
}