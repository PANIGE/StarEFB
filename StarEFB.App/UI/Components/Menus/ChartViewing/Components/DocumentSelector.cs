using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using StarEFB.App.Constants;
using StarEFB.App.Managers.Charts;
using StarEFB.App.Managers.System;
using StarEFB.App.UI.Components.Base;
using StarEFB.App.UI.Components.Menus.ChartViewing.Components.DocSelector;
using StarEFB.App.UI.Components.Menus.ChartViewing.Components.POIBrowser;
using StarEFB.App.Utils;
using StarEFB.Navigation;
using StarEFB.Navigation.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace StarEFB.App.UI.Components.Menus.ChartViewing.Components;

public partial class DocumentSelector : EcamSubmenu<ManualChartViewer>
{
  [Resolved]
  private ManualChartsManager Manager { get; set; }
  [Resolved]
  private NavigationManager Navigation { get; set; }
  private NavigationDatabase Database => Navigation?.Database ?? throw new InvalidOperationException("Object is not loaded and therfore can't access Navigation Database");

  private PointOfInterest? CurrentPoi { get; set; } = null;

  [BackgroundDependencyLoader]
  private void Load()
  {
    Manager.CurrentPOI.ValueChanged += b =>
    {
      CurrentPoi = b.NewValue;
      Refresh();
    };
  }

  private void Refresh()
  {
    ClearInternal();
    ClearSkinningActions();
    if (CurrentPoi == null)
    {
      return;
    }

    FillFlowContainer content = new()
    {
      Direction = FillDirection.Horizontal,
      Spacing = new Vector2(10, 0),
      Margin = new MarginPadding { Horizontal = 5 }
    };

    content.DockWithInsets();

    PhosphorIcon icon = new PhosphorIcon
    {
      Icon = ChartUtils.GetPOIIcon(CurrentPoi.PoiType),
      Size = new Vector2(35),
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft
    };

    Box box = new()
    {
      RelativeSizeAxes = Axes.Y,
      Width = 100,
      Depth = 1,
      Alpha = 0.2f
    };

    AddSkinningAction(s =>
    {
      ColourInfo colour = ColourInfo.GradientHorizontal(s.GetPalette().Primary, s.GetPalette().Primary.Opacity(0));

      box.FadeColour(colour, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
      icon.FadeColour(s.GetPalette().Primary, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
    });

    AddInternal(box);

    Segment titleSegment = new()
    {
      Height = 50,
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft
    };

    TextFlowContainer textFlowContainer = new(s => s.Font = FontConstants.DefaultBold.With(size:20))
    {
      Margin = new MarginPadding() { Horizontal = 10, },
      AutoSizeAxes = Axes.Both,
      MaximumSize = new Vector2(170, 50),
      Anchor = Anchor.Centre,
      Origin = Anchor.Centre,
    };

    titleSegment.OnUpdate += _ => titleSegment.Width = textFlowContainer.DrawWidth + 20;
    textFlowContainer.AddText(CurrentPoi.Name);
    titleSegment.Add(textFlowContainer);
    content.Add(icon);
    content.Add(titleSegment);

    foreach (NavigationDocument doc in CurrentPoi.DocumentIds
      .Select(Database.GetDocument)
      .OrderBy(doc => ChartUtils.GetDocumentPriority(doc.Type))
      .ThenBy(doc => doc.Variant))
    {
      content.Add(new DocumentSelectorButton(doc));
    }

    AddInternal(content);
    OnThemeChanged(CurrentTheme);
  }
}
