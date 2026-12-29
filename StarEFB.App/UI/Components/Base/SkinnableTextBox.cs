using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.UserInterface;
using osu.Framework.Input.Events;
using osu.Framework.Localisation;
using osuTK.Graphics;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Managers.System;
using StarEFB.App.Skinning;
using StarEFB.App.Utils;
using System;

namespace StarEFB.App.UI.Components.Base;

public partial class SkinnableTextBox : BasicTextBox
{
  public Action OnTextChanged { get; set; }

  public LocalisableString? TooltipText { get; set; }
  public LocalisableString? TooltipDesc { get; set; }
  public Drawable CustomTooltip { get; set; }

  protected override float LeftRightPadding => 10;

  protected override float CaretWidth => 3;

  protected bool ShowCaretAtAllTimes { get; set; }

  public bool ReadOnlyWithCaret
  {
    get => ShowCaretAtAllTimes && ReadOnly;
    set
    {
      ShowCaretAtAllTimes = value;
      ReadOnly = value;
    }
  }

  public bool ResetBorderColourOnCommit { get; init; } = true;

  protected override Color4 SelectionColour => CurrentTheme.GetPalette().Primary;

  public Color4 BackgroundColour
  {
    set
    {
      BackgroundUnfocused = value;
      BackgroundFocused = BackgroundUnfocused.Lighten(0.2f);
    }
  }

  public SkinnableTextBox()
  {
    Height = 40;
    TextContainer.Height = 0.5f;
    LengthLimit = 1000;

    Current.DisabledChanged += disabled => Alpha = disabled ? 0.3f : 1;

    CommitOnFocusLost = true;
  }

  [BackgroundDependencyLoader]
  private void Load()
  {
    ThemeManager.ThemeChanged += OnThemeChanged;
  }

  protected void ApplyTheme(Theme theme)
  {
    ThemePalette palette = theme.GetPalette();
    BackgroundColour = palette.SurfaceElevated;
    BackgroundCommit = BorderColour = palette.Primary;
    this.TransformCornerRadiusTo(palette.CornerRadius, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
    this.TransformCornerExponentTo(palette.CornerExponent, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
  }

  public event Action OnFocusLostEvent;

  protected override SpriteText CreatePlaceholder()
  {
    return new SpriteText
    {
      Font = new FontUsage("Varela"),
      Colour = new Color4(70, 70, 70, 255),
      Margin = new MarginPadding
      { Left = 2 }
    };
  }

  protected override void OnFocus(FocusEvent e)
  {
    this.TransformBorderThicknessTo(CurrentTheme.GetPalette().BorderThickness, 100, Easing.Out);

    if (ResetBorderColourOnCommit)
      BorderColour = CurrentTheme.GetPalette().Primary;

    base.OnFocus(e);
  }

  protected override void OnFocusLost(FocusLostEvent e)
  {
    this.TransformBorderThicknessTo(0, 300, Easing.Out);
    OnTextChanged?.Invoke();
    OnFocusLostEvent?.Invoke();
    base.OnFocusLost(e);
  }

  protected override Drawable GetDrawableCharacter(char c)
  {
    /*return new FallingDownContainer
    {
      AutoSizeAxes = Axes.Both,
      Child = new SpriteText
      { Text = c.ToString(), Font = new FontUsage("Varela", Height * 0.5f) }
    };*/

    return new SpriteText
    { Text = c.ToString(), Font = new FontUsage("Varela", Height * 0.5f) };
  }

  protected override void OnUserTextAdded(string added)
  {
    OnTextChanged?.Invoke();
    base.OnUserTextAdded(added);
  }

  protected override void OnUserTextRemoved(string removed)
  {
    OnTextChanged?.Invoke();
    base.OnUserTextRemoved(removed);
  }

  protected override Caret CreateCaret()
  {
    SkinnableCaret caret = new()
    { CaretWidth = CaretWidth };
    caret.OnLoadComplete += d => caret.SelectionColour = SelectionColour;

    return caret;
  }

  private partial class SkinnableCaret : Caret
  {
    private const float CARET_MOVE_TIME = 60;

    public float CaretWidth { get; set; }

    public Color4 SelectionColour { get; set; }

    public SkinnableCaret()
    {
      Size = new Vector2(1, 0.9f);

      Colour = Color4.Transparent;
      Anchor = Anchor.CentreLeft;
      Origin = Anchor.CentreLeft;

      Masking = true;
      CornerRadius = 1;

      InternalChild = new Box
      { RelativeSizeAxes = Axes.Both, Colour = Colour4.White };
    }

    public override void Hide()
    {
      this.FadeOut(200);
    }

    public override void DisplayAt(Vector2 position, float? selectionWidth)
    {
      if (selectionWidth != null)
      {
        this.MoveTo(new Vector2(position.X, position.Y), 60, Easing.Out);
        this.ResizeWidthTo(selectionWidth.Value + CaretWidth / 2, CARET_MOVE_TIME, Easing.Out);
        this.FadeColour(SelectionColour, 200, Easing.Out);
      }
      else
      {
        this.MoveTo(new Vector2(position.X - CaretWidth / 2, position.Y), 60, Easing.Out);
        this.ResizeWidthTo(CaretWidth, CARET_MOVE_TIME, Easing.Out);
        this.FadeColour(Color4.White, 200, Easing.Out).Loop(c => c.FadeTo(0.7f).FadeTo(0.4f, 500, Easing.InOutSine));

      }
    }
  }

  #region Schims from SkinnableDrawable

  [Resolved]
  private ThemeManager ThemeManager { get; set; } = null!;

  protected Theme CurrentTheme => ThemeManager.CurrentTheme;

  protected override void LoadComplete()
  {
    base.LoadComplete();

    ApplyTheme(CurrentTheme);
  }

  private void OnThemeChanged(Theme theme)
  {
    ApplyTheme(theme);
  }

  protected override void Dispose(bool isDisposing)
  {
    if (isDisposing && ThemeManager != null)
      ThemeManager.ThemeChanged -= OnThemeChanged;

    base.Dispose(isDisposing);
  }
  #endregion
}