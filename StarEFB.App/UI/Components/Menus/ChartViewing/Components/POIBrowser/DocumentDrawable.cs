using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Events;
using StarEFB.App.Constants;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Managers.Charts;
using StarEFB.App.Managers.System;
using StarEFB.App.Skinning;
using StarEFB.App.UI.Components.Base;
using StarEFB.App.Utils;
using StarEFB.Navigation;
using StarEFB.Navigation.Enum;
using StarEFB.Navigation.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace StarEFB.App.UI.Components.Menus.ChartViewing.Components.POIBrowser;

public partial class DocumentDrawable : Segment
{
  protected NavigationNode Node { get; }

  public event Action Clicked;
  public event Action SubClicked;

  [Resolved]
  private ManualChartsManager Manager { get; set; }

  [Resolved]
  private NavigationManager Navigation { get; set; }

  private readonly SpriteIcon _icon = new()
  {
    Anchor = Anchor.CentreLeft,
    Origin = Anchor.CentreLeft,
    Size = new Vector2(25),
    X = 5,
  };
  private readonly SpriteText _text = new()
  {
    Anchor = Anchor.CentreLeft,
    Origin = Anchor.CentreLeft,
    Font = FontConstants.Default.With(size: 18),
  };

  private readonly Box _box = new()
  {
    RelativeSizeAxes = Axes.Both,
    Alpha = 0,
    Depth = 1,
  };

  private readonly Box _activeBox = new()
  {
    RelativeSizeAxes = Axes.Both,
    Alpha = 0,
    Depth = 0.9f,
    Width = 0.33f
  };

  public DocumentDrawable(NavigationNode node)
  {
    Node = node ?? throw new ArgumentNullException(nameof(node));
    Height = 35;
    Width = 170;
    Raised = true;
  }

  [BackgroundDependencyLoader]
  private void Load()
  {
    _icon.Icon = GetIcon();
    Add(_icon);
    Add(_box);
    Add(_activeBox);
    _text.Text = Node.Name;

    bool hasChildren = Navigation.Database.GetChildren(Node.Id).Any();

    var types = Navigation.Database.GetAvailableDocumentTypes(Node.Id).ToArray();
    const float badgeWidth = 30;
    const float badgeHeight = 16;
    const float badgeGap = 3;
    float availableWidth = Width - (hasChildren ? 70 : 40);
    int columns = Math.Max(1, (int) ((availableWidth + badgeGap) / (badgeWidth + badgeGap)));
    int rows = (types.Length + columns - 1) / columns;

    Height = rows == 0 ? 35 : 50 + (rows - 1) * (badgeHeight + badgeGap);

    AutoScrollContainer titleContainer = new()
    {
      Width = availableWidth,
      X = 35,
      Height = 22,
      Anchor = rows == 0 ? Anchor.CentreLeft : Anchor.TopLeft,
      Origin = rows == 0 ? Anchor.CentreLeft : Anchor.TopLeft,
      Y = rows == 0 ? 0 : 4,
      ScrollAnchor = Anchor.CentreLeft,
      ScrollOrigin = Anchor.CentreLeft,
      DoScroll = false,
    };

    titleContainer.OnUpdate += _ => titleContainer.DoScroll = IsHovered;
    _text.Anchor = Anchor.TopLeft;
    _text.Origin = Anchor.TopLeft;
    titleContainer.Add(_text);
    Add(titleContainer);

    for (int i = 0; i < types.Length; i++)
    {
      DocumentType type = types[i];
      CircularContainer badgeContainer = new()
      {
        Masking = true,
        Width = badgeWidth,
        Height = badgeHeight,
        X = 35 + (i % columns) * (badgeWidth + badgeGap),
        Y = 28 + (i / columns) * (badgeHeight + badgeGap),
        Children = [new Box
        {
          RelativeSizeAxes = Axes.Both,
          Alpha = 0.2f,
          Depth = 1,
        },
        new SpriteText
        {
          Anchor = Anchor.Centre,
          Origin = Anchor.Centre,
          Font = FontConstants.Default.With(size: 12),
          Text = Enum.GetName(type),
        }]
      };

      AddSkinningAction(s => badgeContainer.TransformBorderThicknessTo(s.GetPalette().BorderThickness, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out));
      AddSkinningAction(s => badgeContainer.TransformCornerExponentTo(s.GetPalette().CornerExponent, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out));

      badgeContainer.Colour = type switch
      {
        DocumentType.LZC => Colour4.FromHex("#10B981"), // Emerald Green - Safe landing / Go
        DocumentType.TAC => Colour4.FromHex("#0EA5E9"), // Sky Blue - Airspace / Navigation
        DocumentType.IAP => Colour4.FromHex("#8B5CF6"), // Violet - Technical instrument procedures
        DocumentType.NFZ => Colour4.FromHex("#EF4444"), // Crimson Red - Danger / Restricted
        DocumentType.CDF => Colour4.FromHex("#F59E0B"), // Amber Gold - Caution / Civilian zones
        DocumentType.GSC => Colour4.FromHex("#14B8A6"), // Teal - Infrastructure / Ground objects
        DocumentType.DOC => Colour4.FromHex("#64748B"), // Slate Grey - Neutral reference material
        _ => Colour4.FromHex("#64748B"),
      };

      Add(badgeContainer);
    }

    if (hasChildren)
    {
      ActionButton subMenu = new()
      {
        Icon = FontAwesome.Solid.ChevronRight,
        Anchor = Anchor.CentreRight,
        Origin = Anchor.CentreRight,
        X = -5,
      };

      subMenu.Action += () => SubClicked?.Invoke();

      Add(subMenu);
    }
  }

  protected override void ApplyTheme(Theme theme)
  {
    base.ApplyTheme(theme);
    ThemePalette palette = theme.GetPalette();
    _icon.FadeColour(palette.Primary, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
    _text.FadeColour(palette.Text, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);

    ColourInfo colour = ColourInfo.GradientHorizontal(palette.Primary, palette.Primary.Opacity(0));

    _activeBox.FadeColour(colour, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
  }

  protected virtual IconUsage GetIcon()
  {
    return Node is NavigationFolder folder ? folder.FolderType switch
    {
      FolderType.System => FontAwesome.Solid.Sun,
      FolderType.Planet => FontAwesome.Solid.Globe,
      FolderType.Moon => FontAwesome.Solid.Moon,
      FolderType.Planetoid => FontAwesome.Solid.Circle,
      FolderType.LagrangePoint => FontAwesome.Solid.Crosshairs,
      FolderType.Group => FontAwesome.Solid.Folder,
      FolderType.Reference => FontAwesome.Solid.BookOpen,
      _ => FontAwesome.Solid.Folder,
    } : FontAwesome.Solid.BookOpen;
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

  protected override void Update()
  {
    base.Update();

    _activeBox.Alpha = StringComparer.OrdinalIgnoreCase.Equals(Manager.CurrentDocument.Value?.OwnerId, Node.Id) ? 0.3f : 0;
  }
}
