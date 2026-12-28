using osu.Framework.Graphics;
using osuTK;
using System;
using System.Collections.Generic;
using System.Text;

namespace StarEFB.App.Utils;

internal static class DrawbleUtils
{
  /// <summary>
  /// Manually calculate self filling space using parent drawspace but taking into account margins
  /// </summary>
  /// <param name="drawable"></param>
  public static void DockWithInsets(this Drawable drawable)
  {
    drawable.RelativeSizeAxes = Axes.None;
    float totalX = drawable.Margin.Left + drawable.Margin.Right;
    float totalY = drawable.Margin.Top + drawable.Margin.Bottom;
    float posX = drawable.Margin.Left;
    float posY = drawable.Margin.Top;
    drawable.Anchor = Anchor.TopLeft;
    drawable.Origin = Anchor.TopLeft;
    drawable.Margin = new MarginPadding(0);
    drawable.OnUpdate += _ =>
    {
      if (drawable.Parent == null)
        return;

      Vector2 targetSize = new(
          Math.Max(0, drawable.Parent.DrawWidth - totalX),
          Math.Max(0, drawable.Parent.DrawHeight - totalY));

      Vector2 targetPosition = new(posX, posY);

      if (drawable.Size != targetSize)
        drawable.Size = targetSize;

      if (drawable.Position != targetPosition)
        drawable.Position = targetPosition;
    };
  }
}
