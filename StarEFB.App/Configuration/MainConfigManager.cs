using osu.Framework.Allocation;
using osu.Framework.Configuration;
using osu.Framework.Graphics;
using osu.Framework.Platform;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Enums.System;
using System;
using System.Collections.Generic;
using System.Text;

namespace StarEFB.App.Configuration;

public partial class MainConfigManager(Storage storage) : IniConfigManager<MainSettings>(storage), IDependencyInjectionCandidate
{
  protected override void InitialiseDefaults()
  {
    SetDefault<bool>(MainSettings.UseOnline, false);
    SetDefault(MainSettings.OnlineUri, string.Empty);
    SetDefault(MainSettings.HostExecutable, string.Empty);
    SetDefault<Theme>(MainSettings.SelectedTheme, Theme.Automatic);
    SetDefault<GenericTheme>(MainSettings.SelectedGenericTheme, GenericTheme.Dark);
  }
}
