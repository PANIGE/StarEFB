using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Configuration;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Events;
using osu.Framework.Localisation;
using osuTK;
using StarEFB.App.Constants;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Managers;
using StarEFB.App.Skinning;
using StarEFB.App.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StarEFB.App.UI.Components.Base;

public partial class DropDown<T> : SkinnableDrawable
{
  private readonly bool _framework;
  private readonly FrameworkSetting _frameworkSetting;
  private Bindable<T> _frameworkValue;
  private Container _available;
  private Box _headerBackground;
  private Box _menuBackground;
  private ThemePalette _palette;
  private bool _expanded;
  private bool _hovered;
  private readonly List<(FlexContainer Container, Box Hover, SpriteText Label)> _rows = new();

  [Resolved]
  private FrameworkConfigManager FrameworkConfigManager { get; set; }

  public T Selected { get; set; }
  public float MaxHeight { get; set; } = 300;
  public SpriteText Title { get; set; }
  public Colour4 HeaderColour { get; set; }
  public Colour4 BackgroundColour { get; set; }
  public AutoScrollContainer AutoScrollContainer { get; private set; }
  public float HeaderHeight { get; set; }
  public ScrollableSection SubMenu { get; set; }
  public FlexContainer Header { get; set; }
  public SpriteIcon Caret { get; set; }
  public Dictionary<LocalisableString, T> Items { get; set; }

  public bool Enabled
  {
    get;
    set
    {
      if (field == value)
        return;

      field = value;

      if (!IsLoaded)
        return;

      if (!value)
      {
        _hovered = false;
        if (HasFocus)
          GetContainingFocusManager()?.ChangeFocus(null);
      }

      RefreshHeader(100);
    }
  } = true;

  public override bool AcceptsFocus => Enabled;
  public override bool HandlePositionalInput => Enabled;
  public override bool HandleNonPositionalInput => Enabled;

  public event Action<FlexContainer, T> SubmenuCreationParameters;
  public event Action OnChange;

  public DropDown(Dictionary<LocalisableString, T> items, T selected)
  {
    Items = items;
    Selected = selected;
    Height = 50;
  }

  public DropDown(Dictionary<string, T> items, T selected)
    : this(items.ToDictionary(x => new LocalisableString(x.Key), x => x.Value), selected)
  {
  }

  public DropDown(FrameworkSetting setting)
  {
    _frameworkSetting = setting;
    _framework = true;
    Height = 50;
  }

  private static bool Equal(T x, T y)
  {
    return EqualityComparer<T>.Default.Equals(x, y);
  }

  [BackgroundDependencyLoader]
  private void Load()
  {
    if (_framework)
    {
      _frameworkValue = FrameworkConfigManager.GetBindable<T>(_frameworkSetting).GetBoundCopy();
      Selected = _frameworkValue.Value;
      Items = new Dictionary<LocalisableString, T>();

      foreach (T item in Enum.GetValues(typeof(T)))
        Items.Add(Enum.GetName(typeof(T), item), item);
    }

    HeaderHeight = Height;
    // The control expands explicitly so a parent FillFlowContainer can reflow.
    AutoSizeAxes = Axes.None;

    Header = new FlexContainer
    {
      Masking = true,
      RelativeSizeAxes = Axes.X,
      Height = HeaderHeight,
      Depth = -1,
    };

    Header.Add(_headerBackground = new Box
    {
      RelativeSizeAxes = Axes.Both,
      Depth = 1,
    });

    AutoScrollContainer = new AutoScrollContainer
    {
      X = 8,
      Height = HeaderHeight * 0.65f,
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft,
      Width = 0,
      Masking = true,
      ResetOnDoScroll = true,
      DoScroll = false,
    };

    AutoScrollContainer.Add(Title = new SpriteText
    {
      Y = 2.5f,
      Text = Items.First(s => Equal(s.Value, Selected)).Key,
      Font = FontConstants.DefaultFont.With(size: HeaderHeight * 0.5f),
      Margin = new MarginPadding { Horizontal = 5 },
    });

    Header.Add(AutoScrollContainer);

    Header.Add(Caret = new SpriteIcon
    {
      Icon = FontAwesome.Solid.CaretLeft,
      Size = new Vector2(HeaderHeight * 0.3f),
      Anchor = Anchor.CentreRight,
      Origin = Anchor.Centre,
      X = -16,
      Depth = -1,
    });

    Header.OnClickEvent += _ =>
    {
      if (Enabled)
        GetContainingFocusManager()?.ChangeFocus(HasFocus ? null : this);
    };
    Header.OnHoverEvent += _ =>
    {
      _hovered = Enabled;
      AutoScrollContainer.DoScroll = _hovered;
      RefreshHeader(100);
    };
    Header.OnHoverLostEvent += _ =>
    {
      _hovered = false;
      AutoScrollContainer.DoScroll = false;
      RefreshHeader(100);
    };

    _available = new Container
    {
      Masking = true,
      RelativeSizeAxes = Axes.X,
      Height = 0,
      Y = HeaderHeight + 4,
      Depth = 0,
    };

    _available.Add(_menuBackground = new Box
    {
      RelativeSizeAxes = Axes.Both,
      Depth = 1,
    });

    _available.Add(SubMenu = new ScrollableSection(Direction.Vertical)
    {
      RelativeSizeAxes = Axes.X,
      Y = 4,
    });

    AddInternal(Header);
    AddInternal(_available);
  }

  protected override void LoadComplete()
  {
    base.LoadComplete();

    ReloadSubmenu();

    _frameworkValue?.BindValueChanged(e => Schedule(() =>
      {
        if (!Equal(Selected, e.NewValue))
          ChangeWOcall(e.NewValue);
      }), true);
  }

  protected override void Update()
  {
    base.Update();
    AutoScrollContainer.Width = Math.Max(0, DrawWidth - 40);

    if (!Enabled && HasFocus)
      GetContainingFocusManager()?.ChangeFocus(null);
  }

  public void ReloadSubmenu()
  {
    if (SubMenu == null)
      return;

    SubMenu.Clear();
    _rows.Clear();

    float offset = 0;
    float height = Math.Max(HeaderHeight - 8, 24);

    foreach (KeyValuePair<LocalisableString, T> item in Items.Where(s => !Equal(s.Value, Selected)))
    {
      FlexContainer row = new()
      {
        Y = offset,
        Height = height,
        RelativeSizeAxes = Axes.X,
        Width = 1,
        Masking = true,
      };

      Box hover = new()
      {
        RelativeSizeAxes = Axes.Both,
        Depth = 1,
        Alpha = 0,
      };

      SpriteText label = new()
      {
        Text = item.Key,
        Anchor = Anchor.CentreLeft,
        Origin = Anchor.CentreLeft,
        Font = FontConstants.DefaultFont.With(size: HeaderHeight * 0.45f),
        X = 12,
      };

      row.Add(hover);
      row.Add(label);
      row.OnLoadComplete += _ => SubmenuCreationParameters?.Invoke(row, item.Value);
      row.OnHoverEvent += _ => hover.FadeIn(100, Easing.Out);
      row.OnHoverLostEvent += _ => hover.FadeOut(100, Easing.Out);
      row.OnClickEvent += _ => ChangeSelected(item.Value);

      _rows.Add((row, hover, label));
      if (_palette != null)
        ApplyRowTheme(row, hover, label, _palette, 0);

      SubMenu.Add(row);
      offset += height + 4;
    }

    SubMenu.Height = Math.Min(MaxHeight, offset);

    if (_expanded)
      ResizeMenu(100);
  }

  public void ChangeSelected(T value)
  {
    if (!Enabled || Equal(Selected, value))
      return;

    ChangeWOcall(value);

    _frameworkValue?.Value = Selected;

    OnChange?.Invoke();
    GetContainingFocusManager()?.ChangeFocus(null);
  }

  public void ChangeWOcall(T value)
  {
    LocalisableString text = Items.First(s => Equal(s.Value, value)).Key;
    Selected = value;

    Title?.Text = text;

    ReloadSubmenu();
  }

  protected override bool OnClick(ClickEvent e)
  {
    return Enabled;
  }

  protected override void OnFocus(FocusEvent e)
  {
    base.OnFocus(e);
    _expanded = Enabled;
    ResizeMenu(100);
    RefreshHeader(100);
  }

  protected override void OnFocusLost(FocusLostEvent e)
  {
    base.OnFocusLost(e);
    _expanded = false;
    ResizeMenu(100);
    RefreshHeader(100);
  }

  private void ResizeMenu(double duration)
  {
    float menuHeight = _expanded ? SubMenu.Height + 8 : 0;
    _available.ResizeHeightTo(menuHeight, duration, Easing.Out);
    this.ResizeHeightTo(HeaderHeight + (_expanded ? menuHeight + 4 : 0), duration, Easing.Out);
    Caret.RotateTo(_expanded ? -90 : 0, duration, Easing.Out);
  }

  private void RefreshHeader(double duration)
  {
    if (_palette == null)
      return;

    _headerBackground.FadeColour(!Enabled ? _palette.Surface
      : _hovered ? _palette.SurfaceHovered : HeaderColour, duration, Easing.Out);
    Title.FadeColour(Enabled ? _palette.Text : _palette.TextDisabled, duration, Easing.Out);
    Caret.FadeColour(Enabled ? _palette.TextMuted : _palette.TextDisabled, duration, Easing.Out);
    Header.TransformBorderColourTo(Enabled && _expanded ? _palette.BorderFocused : _palette.Border, duration, Easing.Out);
  }

  protected override void ApplyTheme(Theme theme)
  {
    double duration = _palette == null ? 0 : ThemeManager.THEME_UPDATE_TRANSITION;
    _palette = ThemePalette.FromTheme(theme);

    HeaderColour = _palette.SurfaceElevated;
    BackgroundColour = _palette.Surface;

    Header.TransformCornerRadiusTo(_palette.CornerRadius, duration, Easing.Out);
    Header.TransformCornerExponentTo(_palette.CornerExponent, duration, Easing.Out);
    Header.TransformBorderThicknessTo(_palette.BorderThickness, duration, Easing.Out);
    _available.TransformCornerRadiusTo(_palette.CornerRadius, duration, Easing.Out);
    _available.TransformCornerExponentTo(_palette.CornerExponent, duration, Easing.Out);
    _available.TransformBorderThicknessTo(_palette.BorderThickness, duration, Easing.Out);
    _available.TransformBorderColourTo(_palette.Border, duration, Easing.Out);
    _menuBackground.FadeColour(BackgroundColour, duration, Easing.Out);

    RefreshHeader(duration);

    foreach ((FlexContainer Container, Box Hover, SpriteText Label) row in _rows)
      ApplyRowTheme(row.Container, row.Hover, row.Label, _palette, duration);
  }

  private static void ApplyRowTheme(FlexContainer row, Box hover, SpriteText label, ThemePalette palette, double duration)
  {
    row.TransformCornerRadiusTo(palette.CornerRadius, duration, Easing.Out);
    row.TransformCornerExponentTo(palette.CornerExponent, duration, Easing.Out);
    hover.FadeColour(palette.SurfaceHovered, duration, Easing.Out);
    label.FadeColour(palette.Text, duration, Easing.Out);
  }

  protected override void Dispose(bool isDisposing)
  {
    if (isDisposing)
      _frameworkValue?.UnbindAll();

    base.Dispose(isDisposing);
  }
}
