using osu.Framework.Allocation;
using StarEFB.App.UI.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace StarEFB.App.Managers;

public class EcamManager
{
  private readonly Dictionary<string, EcamMenu> _menuMap = new();
  private IReadOnlyDictionary<string, EcamMenu> MenuMap => _menuMap.AsReadOnly();
  public IReadOnlyList<EcamMenu> Menus => [.. MenuMap.Values];
  public EcamMenu CandidateMenu { get; private set; } = null;
  public EcamMenu? ForcedMenu { get; set; } = null;
  public EcamMenu CurrentMenu => ForcedMenu ?? CandidateMenu;

  public bool Ready => Menus.Count > 0 && CandidateMenu != null;

  public void Register(EcamMenu menu)
  {
    if (!_menuMap.TryAdd(menu.MenuID, menu))
      throw new InvalidOperationException($"ECAM menu '{menu.MenuID}' is already registered.");
  }

  public void Update()
  {
    EcamMenu? winner = Menus.MaxBy(s => s.GetCurrentWeight()) 
      ?? throw new InvalidOperationException("ECAM requires at least one registered menu.");

    if (CandidateMenu == null || winner == CandidateMenu || winner.GetCurrentWeight() > CandidateMenu.GetCurrentWeight() + 10)
    {
      CandidateMenu = winner;
    }
  }

  public EcamMenu? GetMenu(string id)
  {
    return _menuMap.GetValueOrDefault(id);
  }

  public bool TryGetMenu(string id, out EcamMenu? menu)
  {
    return _menuMap.TryGetValue(id, out menu);
  }

  public void ToggleForcedMenu(string id)
  {
    if (!_menuMap.TryGetValue(id, out EcamMenu? menu))
      return;

    ForcedMenu = ForcedMenu == menu ? null : menu;
  }
}
