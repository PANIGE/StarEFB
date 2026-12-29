using StarEFB.App.Managers.System;
using StarEFB.App.UI.Components.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace StarEFB.App.UI.Components;

public abstract partial class EcamSubmenu<T> : SkinnableDrawable where T : EcamMenu
{
  [Resolved]
  private EcamManager EcamManager { get; set; }

  public EcamSubmenu()
  {
    RelativeSizeAxes = Axes.Both;
    AlwaysPresent = true;
  }

  protected override void Update()
  {
    base.Update();

    if (!EcamManager.Ready)
      return;

    bool active = EcamManager.CurrentMenu.GetType() == typeof(T);

    Alpha = active ? 1 : 0;
    X = active ? 0 : int.MaxValue;
  }
}
