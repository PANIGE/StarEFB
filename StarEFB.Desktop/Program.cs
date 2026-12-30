// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework;
using osu.Framework.Platform;
using System;
using System.Threading;

namespace StarEFB.Desktop;

  public static class Program
  {
      [STAThread]
      public static void Main(string[] args)
      {
        AppDomain.CurrentDomain.FirstChanceException += (_, e) =>
        {
          if (e.Exception is InvalidOperationException ex &&
              ex.Message.Contains("Collection was modified"))
          {
            System.Diagnostics.Debug.WriteLine(
                $"Thread: {Thread.CurrentThread.Name}");

            System.Diagnostics.Debug.WriteLine(ex.ToString());

            System.Diagnostics.Debugger.Break();
          }
        };

        using (GameHost host = Host.GetSuitableDesktopHost(@"star-efb"))
              using (Game game = new())
                  host.Run(game);
      }
  }
