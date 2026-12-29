using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Input.Events;
using osuTK;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Managers;
using StarEFB.App.Skinning;
using System;
using System.Collections.Generic;
using System.Text;

namespace StarEFB.App.UI.Components.Base;

public partial class ScrollableSectionContent(Direction scrollDirection = Direction.Horizontal) 
  : ScrollableSectionContent<Drawable>(scrollDirection) { }

public partial class ScrollableSectionContent<T> : BasicScrollContainer<T> where T : Drawable
{
  private SkinnableScrollbar _scrollbar = null!;
  public ScrollableSectionContent(Direction scrollDirection = Direction.Vertical)
    : base(scrollDirection)
  {
    RelativeSizeAxes = Axes.Both;
  }

  public void ApplyTheme(Theme theme)
  {
    _scrollbar.ApplyTheme(theme);
  }

  protected override bool OnHover(HoverEvent e)
  {
    _scrollbar.FadeIn(250, Easing.OutQuint);
    return base.OnHover(e);
  }

  protected override void OnHoverLost(HoverLostEvent e)
  {
    if (!_scrollbar.IsDragged)
      _scrollbar.FadeOut(250, Easing.OutQuint);
    base.OnHoverLost(e);
  }

  protected override ScrollbarContainer CreateScrollbar(Direction direction)
  {
    return _scrollbar = new SkinnableScrollbar(direction);
  }

  protected partial class SkinnableScrollbar : ScrollbarContainer
  {
    public Container Content { get; }
    public ThemePalette Palette { get; private set; } = null!;
    private Colour4 BaseColor => Palette.SurfaceElevated;
    private Colour4 HoverColor => Palette.SurfaceHovered;
    private Colour4 DragColor => Palette.Primary;

    public SkinnableScrollbar(Direction direction)
      : base(direction)
    {
      Child = Content = new Container
      {
        RelativeSizeAxes = Axes.Both,
        Colour = Colour4.White,
        Masking = true,
        Child = new Box
        { RelativeSizeAxes = Axes.Both, Alpha = 0.7f }
      };
    }

    public override void ResizeTo(float val, int duration = 0, Easing easing = Easing.None)
    {
      float dimSize = Math.Max(10, Palette.CornerRadius * 2);
      Vector2 size = new(dimSize)
      { [(int) ScrollDirection] = val };

      this.ResizeTo(size, duration, easing);
    }

    protected override bool OnHover(HoverEvent e)
    {
      if (IsDragged)
        return base.OnHover(e);

      this.FadeColour(HoverColor, 100, Easing.Out);
      return base.OnHover(e);
    }

    protected override void OnHoverLost(HoverLostEvent e)
    {
      if (IsDragged)
      {
        base.OnHoverLost(e);
        return;
      }

      this.FadeColour(BaseColor, 100, Easing.Out);
      base.OnHoverLost(e);
    }

    protected override bool OnDragStart(DragStartEvent e)
    {
      this.FadeColour(DragColor, 100, Easing.Out);
      return base.OnDragStart(e);
    }

    protected override void OnDragEnd(DragEndEvent e)
    {
      if (IsHovered)
        this.FadeColour(HoverColor, 100, Easing.Out);
      else
      {
        this.FadeColour(BaseColor, 100, Easing.Out);
        this.ScaleTo(1f, 300, Easing.OutElastic);
      }

      if (!Parent.IsHovered)
        this.FadeOut(250, Easing.OutQuint);

      base.OnDragEnd(e);
    }

    internal void ApplyTheme(Theme theme)
    {
      Palette = ThemePalette.FromTheme(theme);
      Content.CornerRadius = Palette.CornerRadius;
      Content.CornerExponent = Palette.CornerExponent;

      if (IsDragged)
        this.FadeColour(DragColor, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
      else if (IsHovered)
        this.FadeColour(HoverColor, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
      else
        this.FadeColour(BaseColor, ThemeManager.THEME_UPDATE_TRANSITION, Easing.Out);
    }
  }
}