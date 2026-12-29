using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.UI.Components.Base;
using StarEFB.App.UI.Components.EcamMenuSelector.Components;
using System;
using System.Collections.Generic;
using System.Text;

namespace StarEFB.App.UI.Components.EcamMenuSelector;

public partial class MenuSelector : Segment<MenuSelectorButton>
{
  private FillFlowContainer<MenuSelectorButton> Content { get; } = new FillFlowContainer<MenuSelectorButton>
  {
    RelativeSizeAxes = Axes.Y,
    AutoSizeAxes = Axes.X,
    Direction = FillDirection.Horizontal,
    Spacing = new osuTK.Vector2(10, 0),
    Anchor = Anchor.CentreRight,
    Origin = Anchor.CentreRight,
    Margin = new MarginPadding { Right = 10 }
  };

  [BackgroundDependencyLoader]
  private void Load()
  {
    AddInternal(Content);
    Anchor = Anchor.TopRight;
    Origin = Anchor.TopRight;
    X = -10;
    Y = 10;
    OnUpdate += (d) => Width = d.Parent?.DrawWidth - 210 ?? 0;
    Height = 35;
  }

  public void RegisterButton(MenuSelectorButton button)
  {
    if (button == null)
      throw new ArgumentNullException(nameof(button));
    if (Content.Contains(button))
      throw new ArgumentException("Button already registered.", nameof(button));

    Schedule(() => Content.Add(button));
  }
}
