using osu.Framework.Graphics.Sprites;
using StarEFB.App.UI.Components.Base;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Utils;
using StarEFB.App.Skinning;
using StarEFB.App.Constants;

namespace StarEFB.App.UI.Components.Menus.Debug.Components;

public partial class TitleValuePair : SkinnableDrawable
{

  public string Title { get => SpriteTextTitle.Text.ToString(); set => SpriteTextTitle.Text = value; }
  public string Value { get => SpriteTextValue.Text.ToString(); set => SpriteTextValue.Text = value; }

  public SpriteText SpriteTextValue { get; } = new SpriteText
  {
    Font = FontConstants.DefaultBold.With(size: 14),
    Anchor = Anchor.CentreRight,
    Origin = Anchor.CentreRight,
    Margin = new MarginPadding { Right = 5 }
  };

  public SpriteText SpriteTextTitle { get; } = new SpriteText
  {
    Font = FontConstants.DefaultBold.With(size: 14),
    Anchor = Anchor.CentreLeft,
    Origin = Anchor.CentreLeft,
    Margin = new MarginPadding { Left = 5 }
  };

  public TitleValuePair(string title, string value)
  {
    Title = title;
    Value = value;
  }

  [BackgroundDependencyLoader]
  private void Load()
  {
    AddRangeInternal([SpriteTextTitle, SpriteTextValue]);
  }

  protected override void ApplyTheme(Theme theme)
  {
    ThemePalette palette = theme.GetPalette();

    SpriteTextValue.FadeColour(palette.Primary, 250, Easing.OutQuint);
    SpriteTextTitle.FadeColour(palette.Text, 250, Easing.OutQuint);
  }
}
