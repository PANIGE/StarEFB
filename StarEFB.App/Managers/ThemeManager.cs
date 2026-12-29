using osu.Framework.Allocation;
using osu.Framework.Threading;
using StarBridger.Contracts.Telemetry.Game.v2;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace StarEFB.App.Managers;

public partial class ThemeManager : IDependencyInjectionCandidate
{
  public const float THEME_UPDATE_TRANSITION = 250;
  public Theme CurrentTheme { get; private set; }
  public event Action<Theme> ThemeChanged;

  [Resolved]
  private StarBridgerManager StarBridger { get; set; }

  [Resolved]
  private MainConfigManager MainConfig { get; set; }

  [Resolved]
  private Scheduler MainScheduler { get; set; }

  private bool _isPlayerSeated;
  private string _shipName;

  private DateTime _playerStatusChange = DateTime.MinValue;

  [BackgroundDependencyLoader] 
  private void Load()
  {
    StarBridger.Client.Actor.Subscribe(actor =>
    {
      bool seated = actor.State?.Locomotion == ActorLocomotionState.Seated;

      MainScheduler.Add(() =>
      {
        if (_isPlayerSeated != seated)
          _playerStatusChange = DateTime.UtcNow;

        _isPlayerSeated = seated;
      });
    });

    StarBridger.Client.Vehicle.Subscribe(vehicle =>
    {
      string shipName = vehicle.ClassName;

      MainScheduler.Add(() => _shipName = shipName);
    });

    CurrentTheme = Theme.GenericDark;
  }

  public void Update()
  {
    Theme configTheme = MainConfig.Get<Theme>(Enums.System.MainSettings.SelectedTheme);

    GenericTheme configGenericTheme = MainConfig.Get<GenericTheme>(Enums.System.MainSettings.SelectedGenericTheme);

    Theme genericFromConfig = configGenericTheme switch
    {
      GenericTheme.Dark => Theme.GenericDark,
      GenericTheme.Light => Theme.GenericLight,
      GenericTheme.HighContrast => Theme.GenericHighContrast,
      _ => Theme.GenericDark
    };

    // Manual themes do not depend on telemetry.
    if (configTheme != Theme.Automatic)
    {
      SetTheme(configTheme);
      return;
    }

    // Wait briefly for vehicle metadata after seat changes.
    if (DateTime.UtcNow - _playerStatusChange < TimeSpan.FromMilliseconds(100))
      return;

    Theme nextTheme = _isPlayerSeated
        ? ThemeUtils.ResolveTheme(configTheme, _shipName, genericFromConfig)
        : genericFromConfig;

    SetTheme(nextTheme);
  }

  private void SetTheme(Theme theme)
  {
    if (CurrentTheme == theme)
      return;

    CurrentTheme = theme;
    ThemeChanged?.Invoke(theme);
  }
}
