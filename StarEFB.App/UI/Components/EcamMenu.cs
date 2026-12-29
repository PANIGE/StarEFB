using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Managers;
using StarEFB.App.UI.Components.Base;
using StarEFB.App.UI.Components.EcamMenuSelector;
using StarEFB.App.UI.Components.EcamMenuSelector.Components;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace StarEFB.App.UI.Components;

public abstract partial class EcamMenu : SkinnableDrawable
{
  protected Guid EcamGUID { get; } = Guid.NewGuid();
  private bool _active = true;

  public override bool HandlePositionalInput => _active;
  public override bool HandleNonPositionalInput => _active;

  public abstract double GetCurrentWeight();
  public abstract string MenuID { get; }
  protected virtual MenuSelectorButton? SelectorButton { get; } = null;

  [Resolved]
  private EcamManager EcamManager { get; set; }

  [BackgroundDependencyLoader]
  private void Load(MenuSelector selector)
  {
    EcamManager.Register(this);
    RelativeSizeAxes = Axes.Both;

    if (SelectorButton != null)
    {
      SelectorButton.MenuID = MenuID;
      selector.RegisterButton(SelectorButton);
    }

    AlwaysPresent = true;
  }

  protected override void Update()
  {
    base.Update();

    if (!EcamManager.Ready)
      return;

    bool active = EcamManager.CurrentMenu == this;

    Alpha = active ? 1 : 0;
    _active = active;
    X = active ? 0 : int.MaxValue;
  }

  protected override void ApplyTheme(Theme theme)
  {
    
  }
}
