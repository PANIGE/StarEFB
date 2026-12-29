using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.UserInterface;
using osu.Framework.Input.Events;
using osu.Framework.Localisation;
using osuTK;
using osuTK.Input;
using StarEFB.App.Constants;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Managers;
using StarEFB.App.Skinning;
using StarEFB.App.Utils;

namespace StarEFB.App.UI.Components.Base;

public partial class SkinnableCheckbox : SkinnableDrawable, IHasCurrentValue<bool>
{
  private readonly BindableWithCurrent<bool> _current = new();
  private readonly Container _indicator;
  private readonly Box _background;
  private readonly SpriteIcon _check;
  private readonly SpriteText _label;
  private ThemePalette _palette;
  private bool _hovered;
  private bool _focused;

  public Bindable<bool> Current
  {
    get => _current.Current;
    set => _current.Current = value;
  }

  public LocalisableString LabelText
  {
    get => _label.Text;
    set => _label.Text = value;
  }

  public bool Enabled
  {
    get => !Current.Disabled;
    set => Current.Disabled = !value;
  }

  public override bool AcceptsFocus => Enabled;
  public override bool HandlePositionalInput => Enabled;
  public override bool HandleNonPositionalInput => Enabled;

  public SkinnableCheckbox()
  {
    Height = 32;

    _indicator = new Container
    {
      Size = new Vector2(22),
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft,
      Masking = true,
    };

    _indicator.Add(_background = new Box
    {
      RelativeSizeAxes = Axes.Both,
      Depth = 1,
    });

    _indicator.Add(_check = new SpriteIcon
    {
      Icon = FontAwesome.Solid.Check,
      Size = new Vector2(14),
      Anchor = Anchor.Centre,
      Origin = Anchor.Centre,
      Alpha = 0,
    });

    _label = new SpriteText
    {
      Font = FontConstants.DefaultFont.With(size: 18),
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft,
      X = 34,
    };

    AddRangeInternal([_indicator, _label]);
  }

  protected override void LoadComplete()
  {
    base.LoadComplete();
    Current.BindValueChanged(_ => RefreshState(100), true);
    Current.BindDisabledChanged(_ =>
    {
      if (!Enabled)
      {
        _hovered = false;
        if (HasFocus)
          GetContainingFocusManager()?.ChangeFocus(null);
      }

      RefreshState(100);
    }, true);
  }

  protected override bool OnClick(ClickEvent e)
  {
    if (!Enabled)
      return false;

    Current.Value = !Current.Value;
    return true;
  }

  protected override bool OnHover(HoverEvent e)
  {
    _hovered = Enabled;
    RefreshState(100);
    return Enabled;
  }

  protected override void OnHoverLost(HoverLostEvent e)
  {
    _hovered = false;
    RefreshState(100);
    base.OnHoverLost(e);
  }

  protected override void OnFocus(FocusEvent e)
  {
    base.OnFocus(e);
    _focused = true;
    RefreshState(100);
  }

  protected override void OnFocusLost(FocusLostEvent e)
  {
    base.OnFocusLost(e);
    _focused = false;
    RefreshState(100);
  }

  protected override void ApplyTheme(Theme theme)
  {
    double duration = _palette == null ? 0 : ThemeManager.THEME_UPDATE_TRANSITION;
    _palette = ThemePalette.FromTheme(theme);

    _indicator.TransformCornerRadiusTo(_palette.CornerRadius, duration, Easing.Out);
    _indicator.TransformCornerExponentTo(_palette.CornerExponent, duration, Easing.Out);
    _indicator.TransformBorderThicknessTo(_palette.BorderThickness, duration, Easing.Out);

    RefreshState(duration);
  }

  private void RefreshState(double duration)
  {
    if (_palette == null)
      return;

    bool selected = Current.Value;

    _background.FadeColour(!Enabled ? _palette.Surface
      : selected ? _palette.Primary
      : _hovered ? _palette.SurfaceHovered : _palette.SurfaceElevated, duration, Easing.Out);

    _check.FadeColour(Enabled ? _palette.PrimaryText : _palette.TextDisabled, duration, Easing.Out);
    _check.FadeTo(selected ? 1 : 0, duration, Easing.Out);
    _label.FadeColour(Enabled ? _palette.Text : _palette.TextDisabled, duration, Easing.Out);

    _indicator.TransformBorderColourTo(Enabled && (_focused || _hovered || selected)
      ? _palette.BorderFocused : _palette.Border, duration, Easing.Out);
  }
}
