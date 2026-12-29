using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Input.Events;
using osu.Framework.Localisation;
using osuTK.Input;
using System;

namespace StarEFB.App.UI.Components.Base;

public partial class FlexContainer : FlexContainer<Drawable>
{
}

public partial class FlexContainer<T> : Container<T> where T : Drawable
{
  public event Action<ClickEvent> OnClickEvent;

  public event Action<MouseDownEvent> OnRightClickEvent;
  public event Action<MouseDownEvent> OnMiddleClickEvent;

  public event Action<DoubleClickEvent> OnDoubleClickEvent;

  public event Action<HoverEvent> OnHoverEvent;

  public event Action<HoverLostEvent> OnHoverLostEvent;

  public event Action<DragEvent> OnDragEvent;

  public event Action<DragStartEvent> OnDragStartEvent;

  public event Action<DragEndEvent> OnDragEndEvent;

  public event Action<ScrollEvent> OnScrollEvent;

  protected override bool OnDoubleClick(DoubleClickEvent e)
  {
    OnDoubleClickEvent?.Invoke(e);
    return OnDoubleClickEvent != null;
  }

  protected override bool OnHover(HoverEvent e)
  {
    OnHoverEvent?.Invoke(e);
    return OnHoverEvent != null;
  }

  protected override void OnHoverLost(HoverLostEvent e)
  {
    OnHoverLostEvent?.Invoke(e);
  }

  protected override bool OnClick(ClickEvent e)
  {
    OnClickEvent?.Invoke(e);
    return OnClickEvent != null;
  }

  protected override void OnDrag(DragEvent e)
  {
    OnDragEvent?.Invoke(e);
  }

  protected override void OnDragEnd(DragEndEvent e)
  {
    OnDragEndEvent?.Invoke(e);
  }

  protected override bool OnDragStart(DragStartEvent e)
  {
    OnDragStartEvent?.Invoke(e);
    return OnDragStartEvent != null;
  }

  protected override bool OnScroll(ScrollEvent e)
  {
    OnScrollEvent?.Invoke(e);
    return OnScrollEvent != null;
  }

  protected override bool OnMouseDown(MouseDownEvent e)
  {
    bool t = base.OnMouseDown(e);

    switch (e.Button)
    {
      case MouseButton.Right:
        OnRightClickEvent?.Invoke(e);
        return OnRightClickEvent != null;
      case MouseButton.Middle:
        OnMiddleClickEvent?.Invoke(e);
        return OnMiddleClickEvent != null;
      default:
        return t;
    }
  }
}