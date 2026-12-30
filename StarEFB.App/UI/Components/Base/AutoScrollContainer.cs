using osu.Framework.Localisation;
using System;

namespace StarEFB.App.UI.Components.Base;

/// <summary>
///   A container that will slowly scroll to the end of the container's <see cref="Direction" /> in case of overflowing
///   content.
/// </summary>
public partial class AutoScrollContainer : Container
{
  /// <summary>
  ///   Scroll Speed, in px per ms
  /// </summary>
  public float ScrollSpeed { get; init; } = 0.2f;

  /// <summary>
  ///   The direction to scroll
  /// </summary>
  public Direction Direction { get; }

  /// <summary>
  ///   The container that holds the content to scroll
  /// </summary>
  public Container ScrollContent { get; }

  /// <summary>
  ///   Whether the container is going forward or backward
  /// </summary>
  public bool GoingForward { get; private set; } = true;

  /// <summary>
  ///   Time in milliseconds to wait before scrolling again
  /// </summary>
  public float WaitTime { get; init; } = 3000;

  /// <summary>
  ///   Time left to wait before scrolling again
  /// </summary>
  public float WaitTimeLeft { get; private set; }

  public new Drawable Child
  {
    get => ScrollContent.Child;
    set => ScrollContent.Child = value;
  }

  public Anchor ScrollAnchor { get => ScrollContent.Anchor; set => ScrollContent.Anchor = value; }
  public Anchor ScrollOrigin { get => ScrollContent.Origin; set => ScrollContent.Origin = value; }

  /// <summary>
  ///   is the scrolling enabled
  /// </summary>
  public bool DoScroll
  {
    get;
    set
    {
      WaitTimeLeft = OnScrollEnableLeftTimer;
      if (!value && ResetOnDoScroll)
      {
        ScrollContent.Position = new Vector2(0);
        GoingForward = true;
      }

      field = value;
    }
  } = true;

  public float OnScrollEnableLeftTimer { get; init; } = 1500;

  /// <summary>
  ///   Do we return to origin position when <see cref="DoScroll" /> is set to false
  /// </summary>
  public bool ResetOnDoScroll { get; set; } = true;

  public AutoScrollContainer(Direction direction = Direction.Horizontal)
  {
    Direction = direction;
    Masking = true;

    ScrollContent = new Container
    { AutoSizeAxes = Axes.Both };

    AddInternal(ScrollContent);
  }

  protected override void Update()
  {
    base.Update();

    if (!DoScroll)
      return;

    float speed = ScrollSpeed * (float) Clock.ElapsedFrameTime * (GoingForward ? -1 : 1);

    if (ScrollContent.DrawWidth < DrawWidth)
    {
      ScrollContent.X = 0;

      if (Direction == Direction.Horizontal)
        return;
    }

    if (ScrollContent.DrawHeight < DrawHeight)
    {
      ScrollContent.Y = 0;

      if (Direction == Direction.Vertical)
        return;
    }

    if (WaitTimeLeft > 0)
    {
      WaitTimeLeft -= (float) Clock.ElapsedFrameTime;
      return;
    }

    if (Direction == Direction.Horizontal)
    {
      ScrollContent.X += speed;

      switch (GoingForward)
      {
        case true when ScrollContent.X < DrawWidth - ScrollContent.DrawWidth:
          ScrollContent.X = DrawWidth - ScrollContent.DrawWidth;
          GoingForward = false;
          WaitTimeLeft = WaitTime;
          break;

        case false when ScrollContent.X >= 0:
          ScrollContent.X = 0;
          GoingForward = true;
          WaitTimeLeft = WaitTime;
          break;
      }
    }
    else
    {
      ScrollContent.Y += speed;

      if (GoingForward && ScrollContent.Y < DrawHeight - ScrollContent.DrawHeight)
      {
        ScrollContent.Y = DrawHeight - ScrollContent.DrawHeight;
        GoingForward = false;
        WaitTimeLeft = WaitTime;
      }
      else
      {
        ScrollContent.Y = 0;
        GoingForward = true;
        WaitTimeLeft = WaitTime;
      }
    }
  }

  public override void Add(Drawable drawable)
  {
    ScrollContent.Add(drawable);
  }

  public override bool Remove(Drawable drawable, bool disposeImmediately)
  {
    return ScrollContent.Remove(drawable, disposeImmediately);
  }

  public override void Clear(bool disposeChildren)
  {
    ScrollContent.Clear(disposeChildren);
  }

  public void ResetScrolling()
  {
    GoingForward = true;
    ScrollContent.Position = new Vector2(0);
    WaitTimeLeft = WaitTime;
  }
}