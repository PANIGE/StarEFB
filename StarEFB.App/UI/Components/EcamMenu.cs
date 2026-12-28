using osu.Framework.Allocation;
using osu.Framework.Graphics.Containers;
using StarEFB.App.Managers;
using StarEFB.App.UI.Components.Base;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace StarEFB.App.UI.Components;

public abstract partial class EcamMenu : CompositeDrawable
{

  private bool _active = true;

  public override bool HandlePositionalInput => _active;
  public override bool HandleNonPositionalInput => _active;

  public abstract double GetCurrentWeight();
  public abstract string MenuID { get; }

  [Resolved]
  private EcamManager EcamManager { get; set; }

  [BackgroundDependencyLoader]
  private void Load()
  {
    EcamManager.Register(this);
  }

  protected override void Update()
  {
    base.Update();

    if (!EcamManager.Ready)
      return;

    bool active = EcamManager.CurrentMenu == this;

    Alpha = active ? 1 : 0;
    _active = active;
  }
}
