using Google.Protobuf.WellKnownTypes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Layout;

public partial class PhosphorIcon : CompositeDrawable
{
  private const float FONT_SIZE = 100;

  public IconUsage Icon
  {
    get;
    set
    {
      field = value;

      bool isDuotone =
          value.FontName == "Phosphor-Duotone"
          && (value.Icon & 1) == 1;

      Foreground.Text = value.Icon.ToString();
      Foreground.Font = Foreground.Font.With(
          size: Math.Min(DrawWidth, DrawHeight) * 2,
          family: value.Family,
          weight: value.Weight);

      Background.Alpha = isDuotone ? 0.2f : 0f;

      if (isDuotone)
      {
        Background.Text = ((char) (value.Icon - 1)).ToString();
        Background.Font = Foreground.Font;
      }
    }
  }

  protected override bool OnInvalidate(Invalidation invalidation, InvalidationSource source)
  {
    Foreground.Font = Foreground.Font.With(size: Math.Min(DrawWidth, DrawHeight) * 2);
    Background.Font = Foreground.Font;

    return base.OnInvalidate(invalidation, source);
  }

  public SpriteText Foreground { get; } = new()
  {
    Anchor = Anchor.TopCentre,
    Origin = Anchor.TopCentre,
    Depth = -1,
    UseFullGlyphHeight = true,
  };

  public SpriteText Background { get; } = new()
  {
    Anchor = Anchor.TopCentre,
    Origin = Anchor.TopCentre,
    Depth = 1,
    UseFullGlyphHeight = true,
  };

  [BackgroundDependencyLoader]
  private void Load()
  {
    AddInternal(Foreground);
    AddInternal(Background);
  }

  protected override void Update()
  {
    base.Update();
  }
}