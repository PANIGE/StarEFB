using osu.Framework.Graphics;
using StarEFB.App.Enums.Skinning;
using System;
using System.Collections.Generic;
using System.Text;

namespace StarEFB.App.UI.Components.Base;

public partial class ScrollableSection(Direction scrollDirection = Direction.Vertical) : ScrollableSection<Drawable>(scrollDirection) {}

public partial class ScrollableSection<T> : SkinnableDrawable where T : Drawable
{
  public ScrollableSection(Direction scrollDirection = Direction.Vertical)
  {
    Content = new ScrollableSectionContent<T>(scrollDirection)
    {
      RelativeSizeAxes = Axes.Both
    };
    AddInternal(Content);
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

  public ScrollableSectionContent<T> Content { get; }
  protected override void ApplyTheme(Theme theme)
  {
    Content.ApplyTheme(theme);
  }
}
