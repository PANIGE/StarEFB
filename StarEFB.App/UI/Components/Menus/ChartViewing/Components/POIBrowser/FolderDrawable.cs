using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Events;
using StarEFB.App.Constants;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Skinning;
using StarEFB.App.UI.Components.Base;
using StarEFB.App.Utils;
using StarEFB.Navigation.Enum;
using StarEFB.Navigation.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StarEFB.App.UI.Components.Menus.ChartViewing.Components.POIBrowser;

public partial class FolderDrawable : Segment
{
  private readonly NavigationFolder _folder;

  public event Action Clicked;

  private readonly SpriteIcon _icon = new()
  {
    Anchor = Anchor.CentreLeft,
    Origin = Anchor.CentreLeft,
    Size = new Vector2(25),
    X = 5,
  };

  private readonly SpriteIcon _next = new()
  {
    Icon = FontAwesome.Solid.ChevronRight,
    Anchor = Anchor.CentreRight,
    Origin = Anchor.CentreRight,
    Size = new Vector2(20),
    X = -5,
  };

  private readonly SpriteText _text = new()
  {
    Anchor = Anchor.CentreLeft,
    Origin = Anchor.CentreLeft,
    Font = FontConstants.Default.With(size:20),
    X = 35,
  };

  private readonly Box _box = new()
  {
    RelativeSizeAxes = Axes.Both,
    Alpha = 0,
    Depth = 1,
  };

  public FolderDrawable(NavigationFolder folder)
  {
    _folder = folder;
    Raised = true;
    Height = 35;
    Width = 170;
  }

  [BackgroundDependencyLoader]
  private void Load()
  {
    _icon.Icon = GetIcon();
    Add(_icon);
    _text.Text = _folder.Name;
    Add(_text);
    Add(_next);
    Add(_box);
  }

  protected override void ApplyTheme(Theme theme)
  {
    base.ApplyTheme(theme);
    ThemePalette palette = theme.GetPalette();
    _icon.Colour = palette.Primary;
    _text.Colour = palette.TextMuted;
  }

  private IconUsage GetIcon()
  {
    return _folder.FolderType switch
    {
      FolderType.System => FontAwesome.Solid.Sun,
      FolderType.Planet => FontAwesome.Solid.Globe,
      FolderType.Moon => FontAwesome.Solid.Moon,
      FolderType.Planetoid => FontAwesome.Solid.Circle,
      FolderType.LagrangePoint => FontAwesome.Solid.Crosshairs,
      FolderType.Group => FontAwesome.Solid.Folder,
      FolderType.Reference => FontAwesome.Solid.BookOpen,
      _ => throw new NotImplementedException(),
    };
  }

  protected override bool OnHover(HoverEvent e)
  {
    base.OnHover(e);
    _box.FadeTo(0.2f, 100, Easing.Out);
    return true;
  }

  protected override void OnHoverLost(HoverLostEvent e)
  {
    base.OnHoverLost(e);
    _box.FadeTo(0, 100, Easing.Out);
  }

  protected override bool OnClick(ClickEvent e)
  {
    base.OnClick(e);
    Clicked?.Invoke();
    return true;
  }
}
