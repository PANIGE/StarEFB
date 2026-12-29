using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using StarEFB.App.Constants;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Utils;

namespace StarEFB.App.UI.Components.Base;

public partial class LoadingSpinner : SkinnableDrawable
{
  private readonly SpriteIcon _bottomicon = new()
  {
    Icon = Phosphor.Regular.CircleNotch,
    RelativeSizeAxes = Axes.Both,
    Depth = 1,
    Alpha = 0.3f,
    Anchor = Anchor.Centre,
    Origin = Anchor.Centre,
  };
  private readonly SpriteIcon _topIcon = new()
  {
    Icon = Phosphor.Regular.Spinner,
    RelativeSizeAxes = Axes.Both,
    Depth = 1,
    Size = new osuTK.Vector2(0.7f),
    Anchor = Anchor.Centre,
    Origin = Anchor.Centre,
  };
  private readonly Circle _circle = new()
  {
    Size = new osuTK.Vector2(0.4f),
    Anchor = Anchor.Centre,
    Origin = Anchor.Centre,
    RelativeSizeAxes = Axes.Both,
  };

  [BackgroundDependencyLoader]
  private void Load()
  {
    _bottomicon.OnLoadComplete += _ => _bottomicon.Spin(1000, RotationDirection.Clockwise);

    _topIcon.OnLoadComplete += _ => _topIcon.Spin(1500, RotationDirection.Counterclockwise);

    AddInternal(_bottomicon);
    AddInternal(_topIcon);
    AddInternal(_circle);
  }

  protected override void ApplyTheme(Theme theme)
  {
    _bottomicon.Colour = theme.GetPalette().Primary;
    _topIcon.Colour = theme.GetPalette().Primary;
   _circle.Colour = theme.GetPalette().Text;

  }
}
