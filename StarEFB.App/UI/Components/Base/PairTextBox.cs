using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using StarEFB.App.Constants;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Managers;
using StarEFB.App.Skinning;
using StarEFB.App.Utils;
using System;

namespace StarEFB.App.UI.Components.Base;

public partial class PairTextBox : SkinnableDrawable
{
  public LocalisableString Title { get; set; }
  public LocalisableString Placeholder { get; set; }
  public string Text { get => TextBox.Text; init => TextBox.Text = value; }

  public SkinnableTextBox TextBox { get; set; } = new SkinnableTextBox
  {
    RelativeSizeAxes = Axes.X,
    Width = 0.75f,
    Anchor = Anchor.CentreRight,
    Origin = Anchor.CentreRight,
    Depth = -1,
    Height = 50,
  };

  private readonly Box _bgBox = new()
  {
    RelativeSizeAxes = Axes.Both
  };

  private readonly SpriteText _title = new()
  {
    Anchor = Anchor.CentreLeft,
    Origin = Anchor.CentreLeft,
    Font = FontConstants.DefaultFont.With(size:30),
    X = 10
  };

  public event Action OnTextChanged;

  public event Action OnCommit;

  protected override void ApplyTheme(Theme theme)
  {
    ThemePalette palette = theme.GetPalette();
    _bgBox.Colour = palette.Surface.Lighten(0.2f);
    _title.Colour = palette.PrimaryText;
    this.TransformCornerRadiusTo(palette.CornerRadius, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
    this.TransformCornerExponentTo(palette.CornerExponent, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
  }

  [BackgroundDependencyLoader]
  private void Load()
  {
    Height = 50;
    Masking = true;

    TextBox.OnTextChanged += delegate
    {
      Title = TextBox.Text;
    };

    TextBox.OnTextChanged += OnTextChanged;

    TextBox.OnCommit += delegate
    {
      OnCommit?.Invoke();
    };

    _title.Text = Title;

    AddRangeInternal(
    [ TextBox, 
      _bgBox,
      _title]);
  }
}