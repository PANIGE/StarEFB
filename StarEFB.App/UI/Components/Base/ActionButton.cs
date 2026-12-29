using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Events;
using osu.Framework.Localisation;
using StarEFB.App.Constants;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Managers.System;
using StarEFB.App.Skinning;
using StarEFB.App.UI.Components.Base;
using StarEFB.App.Utils;
using System;

namespace StarEFB.App.UI.Components.Base;

public partial class ActionButton : SkinnableDrawable
{
  public IconUsage Icon { get; init; }
  public LocalisableString? Text { get; init; } = null;
  public event Action Action;

  public BindableBool Enabled { get; } = new BindableBool(true);

  private Container<Box> BottomLine { get; } = new Container<Box>
  {
    RelativeSizeAxes = Axes.X,
    Height = 3,
    Masking = true,
    Width = 0.7f,
    Anchor = Anchor.BottomCentre,
    Origin = Anchor.Centre,
    Y = -3f,
    Alpha = 0,
    Scale = new Vector2(0.75f),
    Child = new Box
    {
      RelativeSizeAxes = Axes.Both,
    },
    Depth = -1,
    BypassAutoSizeAxes = Axes.X,
  };

  private Box Background { get; } = new Box
  {
    RelativeSizeAxes = Axes.Both,
    Alpha = 0,
    Depth = 1,
    BypassAutoSizeAxes = Axes.X,
  };

  public ActionButton()
  {
    Height = 30;
    AutoSizeAxes = Axes.X;
    Masking = true;
  }

  [BackgroundDependencyLoader]
  private void Load()
  {
    if (Icon.FontName == "Phosphor-Duotone")
    {
      AddInternal(new PhosphorIcon
      {
        Icon = Icon,
        Size = new Vector2(20, 20),
        Margin = new MarginPadding(5f),
        Anchor = Anchor.CentreLeft,
        Origin = Anchor.CentreLeft
      });
    }
    else
    {
      AddInternal(new SpriteIcon
      {
        Icon = Icon.FontName == "Phosphor" ? Icon.With(weight: "Bold") : Icon,
        Size = new Vector2(20, 20),
        Margin = new MarginPadding(5f),
        Anchor = Anchor.CentreLeft,
        Origin = Anchor.CentreLeft
      });
    }

    if (Text != null)
    {
      SpriteText text = new()
      {
        Text = Text.Value,
        Font = FontConstants.Default.With(size: 14, weight: "Bold"),
        Anchor = Anchor.CentreLeft,
        Origin = Anchor.CentreLeft,
        Margin = new MarginPadding { Left = 30, Right = 5 }
      };
      AddInternal(text);
    }
    else
    {
      AutoSizeAxes = Axes.None;
      Width = 30;
    }

    AddInternal(BottomLine);
    AddInternal(Background);

    Enabled.BindValueChanged(e => this.FadeTo(e.NewValue ? 1f : 0.4f, 100, Easing.Out), true);
  }

  protected override bool OnClick(ClickEvent e)
  {
    base.OnClick(e);

    if (!Enabled.Value)
      return false;

    Background.FinishTransforms();
    Background.Alpha = 0.5f;
    Background.FadeTo(IsHovered ? 0.2f : 0f, 150, Easing.Out);

    Action?.Invoke();
    return true;
  }

  protected override bool OnHover(HoverEvent e)
  {
    base.OnHover(e);

    if (!Enabled.Value)
      return false;

    BottomLine.FadeIn(100, Easing.Out);
    BottomLine.ScaleTo(1, 100, Easing.Out);
    Background.FadeTo(0.2f, 100, Easing.Out);
    return true;
  }

  protected override void OnHoverLost(HoverLostEvent e)
  {
    BottomLine.FadeOut(100, Easing.Out);
    BottomLine.ScaleTo(0.75f, 100, Easing.Out);
    Background.FadeOut(100, Easing.Out);

    base.OnHoverLost(e);
  }

  protected override void ApplyTheme(Theme theme)
  {
    ThemePalette palette = ThemePalette.FromTheme(theme);
    BottomLine.FadeColour(palette.Primary, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
    BottomLine.TransformCornerRadiusTo(Math.Clamp(palette.CornerRadius, 0, 1.5f), ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
    BottomLine.TransformCornerExponentTo(palette.CornerExponent, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);

    this.TransformCornerRadiusTo(palette.CornerRadius, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
    this.TransformCornerExponentTo(palette.CornerExponent, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
  }
}
