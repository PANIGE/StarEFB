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

namespace StarEFB.App.UI.Components.EcamMenuSelector.Components;

public partial class MenuSelectorButton : SkinnableDrawable
{
  public LocalisableString? Text { get; init; } = null;
  public IconUsage? Icon { get; init; } = null;
  public string MenuID { get; set; }
  private bool _active = false;
  private bool _wasActive = false;
  private PhosphorIcon? _icon;

  private bool _forced = false;
  private bool _wasForced = false;

  private const float INACTIVE_ALPHA = 0.5f;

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
      Alpha = INACTIVE_ALPHA,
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

  [Resolved]
  private EcamManager Manager { get; set; } = null!;

  [BackgroundDependencyLoader]
  private void Load()
  {
    Height = 30;
    AutoSizeAxes = Axes.X;
    Anchor = Anchor.CentreRight;
    Origin = Anchor.CentreRight;
    Masking = true;

    if (Text == null && Icon == null)
      throw new ArgumentException("At least one of Text or Icon must be provided.", nameof(Text));

    int x = 0;

    if (Icon != null)
    {
      _icon = new PhosphorIcon
      {
        Icon = Icon.Value,
        Size = new Vector2(20, 20),
        Margin = new MarginPadding(5f),
        Anchor = Anchor.CentreLeft,
        Origin = Anchor.CentreLeft
      };
      AddInternal(_icon);
      x += 25;
    }

    if (Text != null)
    {
      SpriteText text = new()
      {
        Text = Text.Value,
        Font = FontConstants.DefaultBold.With(size: 14),
        Anchor = Anchor.CentreLeft,
        Origin = Anchor.CentreLeft,
        Margin = new MarginPadding { Left = x + 5, Right = 5 }
      };
      AddInternal(text);
    }

    AddInternal(BottomLine);
    AddInternal(Background);
  }

  protected override void Update()
  {
    base.Update();

    _active = Manager.CurrentMenu?.MenuID == MenuID;
    _forced = Manager.ForcedMenu?.MenuID == MenuID;

    if (_active != _wasActive)
    {
      if (_icon != null && Icon != null)
        _icon.Icon = _active ? Icon.Value.With(weight: "Fill") : Icon.Value;

      if (_active)
        OnEnable();
      else
        OnDisable();

      _wasActive = _active;
    }

    if (_forced != _wasForced)
    {
      this.TransformBorderThicknessTo(_forced ? CurrentTheme.GetPalette().BorderThickness * 3 : 0, 100, Easing.Out);

      _wasForced = _forced;
    }
  }

  protected override bool OnClick(ClickEvent e)
  {
    base.OnClick(e);

    Manager.ToggleForcedMenu(MenuID);
    return true;
  }

  private void OnDisable()
  {
    BottomLine.Child.FadeTo(INACTIVE_ALPHA, 100, Easing.Out);
    if (IsHovered)
    {

    }
    else
    {
      BottomLine.FadeOut(300, Easing.Out);
      BottomLine.ScaleTo(0.75f, 300, Easing.Out);
      Background.FadeOut(300, Easing.Out);
    }
  }

  private void OnEnable()
  {
    BottomLine.Child.FadeIn(100, Easing.Out);
    if (IsHovered)
    {
      Background.FinishTransforms();
      Background.Alpha = 0.5f;
      Background.FadeTo(0.2f, 100, Easing.Out);
    }
    else
    {
      BottomLine.FadeIn(100, Easing.Out);
      BottomLine.ScaleTo(1, 100, Easing.Out);
      Background.FadeTo(0.1f, 100, Easing.Out);
    }
  }

  protected override bool OnHover(HoverEvent e)
  {
    base.OnHover(e);
    BottomLine.FadeIn(100, Easing.Out);
    BottomLine.ScaleTo(1, 100, Easing.Out);
    Background.FadeTo(0.2f, 100, Easing.Out);
    return true;
  }

  protected override void OnHoverLost(HoverLostEvent e)
  {
    if (_active)
    {
      BottomLine.FadeTo(1, 100, Easing.Out);
      Background.FadeTo(0.1f, 100, Easing.Out);
    }
    else
    {
      BottomLine.FadeOut(100, Easing.Out);
      BottomLine.ScaleTo(0.75f, 100, Easing.Out);
      Background.FadeOut(100, Easing.Out);
    }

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

    this.TransformBorderColourTo(palette.Primary, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);

    if (_active && Manager.ForcedMenu?.MenuID == MenuID)
      this.TransformBorderThicknessTo(palette.BorderThickness * 3, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
  }
}
