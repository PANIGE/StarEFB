
using osu.Framework.Bindables;
using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Events;
using StarEFB.App.Constants;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Managers.Charts;
using StarEFB.App.Managers.System;
using StarEFB.App.Skinning;
using StarEFB.App.UI.Components.Base;
using StarEFB.App.Utils;
using StarEFB.Navigation.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace StarEFB.App.UI.Components.Menus.ChartViewing.Components.DocSelector;

public partial class DocumentSelectorButton : Segment
{
  public DocumentSelectorButton(NavigationDocument document)
  {
    Raised = true;
    Document = document;
    Height = 50;
    Width = 150;
    Anchor = Anchor.CentreLeft;
    Origin = Anchor.CentreLeft;
    CurrentColour = ChartUtils.GetBadgeColor(document.Type);
  }

  public NavigationDocument Document { get; }

  private Box _bg = new()
  {
    RelativeSizeAxes = Axes.Both,
    Alpha = 0,
    Depth = 1,
  };
  private AutoScrollContainer _autoScrollContainer;

  [Resolved]
  private ManualChartsManager Manager { get; set; }
  private ColourInfo CurrentColour { get; }

  [BackgroundDependencyLoader]
  private void Load()
  {
    AddInternal(_bg);

    Box topBar = new()
    {
      RelativeSizeAxes = Axes.X,
      Height = 5,
      Colour = CurrentColour,
    };

    AddInternal(topBar);

    const int font_size = 15;

    SpriteText typeText = new()
    {
      Text = Enum.GetName(Document.Type),
      Font = FontConstants.DefaultBold.With(size: font_size),
      X = 5,
      Colour = CurrentColour,
      Y = 10,
    };

    AddInternal(typeText);

    FillFlowContainer pageCount = new()
    {
      AutoSizeAxes = Axes.X,
      Height = font_size,
      Direction = FillDirection.Horizontal,
      Anchor = Anchor.TopRight,
      Origin = Anchor.TopRight,
      Spacing = new Vector2(5, 0),
      X = -5,
      Y = 10
    };

    pageCount.Add(new PhosphorIcon
    {
      Icon = Phosphor.Light.Stack,
      Size = new Vector2(font_size)
    });

    pageCount.Add(new SpriteText
    {
      Text = Document.Pages.Length.ToString(),
      Font = FontConstants.DefaultLight.With(size: font_size),
      Size = new Vector2(font_size)
    });

    AddInternal(pageCount);

    SpriteText title = new()
    {
      Text = ChartUtils.GetShortDocumentTitle(Document),
      Font = FontConstants.Default.With(size: 20),
    };

    _autoScrollContainer = new AutoScrollContainer()
    {
      Child = title,
      Width = 140,
      Height = 20,
      DoScroll = false,
      Anchor = Anchor.BottomLeft,
      Origin = Anchor.BottomLeft,
      X = 5,
      Y = -5,
      OnScrollEnableLeftTimer = 0,
    };

    AddInternal(_autoScrollContainer);

    Manager.CurrentDocument.ValueChanged += CurrentDocument_ValueChanged;

    AddSkinningAction(s =>
    {
      if (Document.Id == Manager.CurrentDocument.Value.Id)
      {
        this.TransformBorderColourTo(CurrentColour, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
        this.TransformBorderThicknessTo(s.GetPalette().BorderThickness * 3, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
      }
      else
      {
        this.TransformBorderColourTo(s.GetPalette().Border, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
        this.TransformBorderThicknessTo(s.GetPalette().BorderThickness, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
      }
    });
  }

  private void CurrentDocument_ValueChanged(ValueChangedEvent<NavigationDocument> b)
  {
    if (Document.Id == b.NewValue.Id)
    {
      this.TransformBorderColourTo(CurrentColour, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
      this.TransformBorderThicknessTo(CurrentTheme.GetPalette().BorderThickness * 3, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
    }
    else
    {
      this.TransformBorderColourTo(CurrentTheme.GetPalette().Border, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
      this.TransformBorderThicknessTo(CurrentTheme.GetPalette().BorderThickness, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
    }
  }

  protected override void Dispose(bool isDisposing)
  {
    Manager.CurrentDocument.ValueChanged -= CurrentDocument_ValueChanged;
    base.Dispose(isDisposing);
  }

  protected override bool OnHover(HoverEvent e)
  {
    base.OnHover(e);
    _bg.FadeTo(0.2f, 100, Easing.Out);
    _autoScrollContainer.DoScroll = true;
    return true;
  }

  protected override void OnHoverLost(HoverLostEvent e)
  {
    base.OnHoverLost(e);
    _bg.FadeOut(100, Easing.Out);
    _autoScrollContainer.DoScroll = false;
  }

  protected override bool OnClick(ClickEvent e)
  {
    base.OnClick(e);
    if (Manager.CurrentDocument.Value.Id != Document.Id)
    {
      _bg.FlashColour(CurrentColour, 300, Easing.Out);
      Manager.SelectDocument(Document);
    }

    return true;
  }

  protected override void ApplyTheme(Theme theme)
  {
    ThemePalette palette = theme.GetPalette();
    this.TransformCornerRadiusTo(palette.CornerRadius, ThemeManager.THEME_UPDATE_TRANSITION, Easing.OutQuint);
    this.TransformCornerExponentTo(palette.CornerExponent, ThemeManager.THEME_UPDATE_TRANSITION, Easing.OutQuint);
    BackgroundBox.FadeColour(Raised ? palette.SurfaceElevated : palette.Surface, ThemeManager.THEME_UPDATE_TRANSITION, Easing.OutQuint);
  }
}
