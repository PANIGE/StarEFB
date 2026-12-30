using osu.Framework;
using osu.Framework.Configuration;
using osu.Framework.Graphics.Textures;
using osu.Framework.Input.Events;
using osu.Framework.IO.Stores;
using osu.Framework.Localisation;
using osu.Framework.Platform;
using StarEFB.App.Enums.System;
using StarEFB.App.Localisation;
using StarEFB.App.Managers.Charts;
using StarEFB.App.Managers.System;
using StarEFB.App.UI.Components.Base;
using StarEFB.App.UI.Components.EcamMenuSelector;
using StarEFB.App.UI.Components.Menus.ChartViewing;
using StarEFB.App.UI.Components.Menus.ChartViewing.Components;
using StarEFB.App.UI.Components.Menus.ChartViewing.Components.POIBrowser;
using StarEFB.App.UI.Components.Menus.Debug;
using StarEFB.App.UI.Components.Menus.Settings;
using StarEFB.App.UI.Components.Status;
using StarEFB.App.Utils;
using StarEFB.Ressources;
using System;

namespace SampleGame;

public partial class GameBase : Game
{
  protected override Container<Drawable> Content { get; }
  protected DependencyContainer DependencyContainer { get; private set; }
  protected MainConfigManager MainConfigManager { get; private set; }
  protected StarBridgerManager StarBridger { get; private set; }
  protected ThemeManager Theme { get; private set; }
  protected EcamManager Ecam { get; private set; }
  protected MenuSelector EcamMenuSelector { get; private set; }
  protected NavigationManager NavigationManager { get; private set; }
  protected ManualChartsManager ManualChartsManager { get; private set; }
  private Storage Storage { get; set; }

  private Segment MainDisplay { get; } = new()
  {
    Depth = 0,
    Margin = new MarginPadding()
    {
      Top = 55,
      Bottom = 110,
      Left = 200,
      Right = 10
    },
  };

  private Segment RightDisplay { get; } = new()
  {
    Depth = 0,
    X = 10,
    Y = 10,
    Width = 180,
  };

  private Segment BottomDisplay { get; } = new()
  {
    Depth = 0,
    X = -10,
    Y = -40,
    Height = 60,
    Anchor = Anchor.BottomRight,
    Origin = Anchor.BottomRight,
  };

  protected GameBase()
  {
    // Ensure game and tests scale with window size and screen DPI.
    base.Content.Add(Content = new DrawSizePreservingFillContainer
    { // You may want to change TargetDrawSize to your "default" resolution, which will decide how things scale and position when using absolute coordinates.
      TargetDrawSize = new Vector2(1280, 800)
    });
  }

  protected override IReadOnlyDependencyContainer CreateChildDependencies(IReadOnlyDependencyContainer parent)
  {
    return DependencyContainer ??= new DependencyContainer(base.CreateChildDependencies(parent));
  }

  protected override LocalisationManager CreateLocalisationManager(FrameworkConfigManager frameworkConfig)
  {
    LocalisationManager manager = base.CreateLocalisationManager(frameworkConfig);

    foreach (Language lang in Enum.GetValues<Language>())
      manager.AddLanguage(lang.ToString(), lang == Language.DEBUG ? new DebugLocalisationStore() : new LocalisationStore(lang));

    return manager;
  }

  [BackgroundDependencyLoader]
  private void Load(FrameworkConfigManager manager)
  {
    if (string.IsNullOrEmpty(manager.Get<string>(FrameworkSetting.Locale)))
      manager.SetValue(FrameworkSetting.Locale, Language.EN_GB.ToString());

    InitializeStorage();
    InitializeDependencies();
    InitializeUserInterface();
  }

  private void InitializeUserInterface()
  {
    Content.Add(new Background
    {
      Depth = 1,
    });

    MainDisplay.DockWithInsets();
    RightDisplay.OnUpdate += drawable => drawable.Height = drawable.Parent.DrawHeight - 50;
    BottomDisplay.OnUpdate += drawable => drawable.Width = drawable.Parent.DrawWidth - 210;

    InitializeMenus();

    Content.Add(MainDisplay);
    Content.Add(RightDisplay);
    Content.Add(BottomDisplay);
    Content.Add(EcamMenuSelector);
    Content.Add(new StatusBar
    {
      Origin = Anchor.BottomCentre,
      Anchor = Anchor.BottomCentre,
      RelativeSizeAxes = Axes.X,
    });
  }

  private void InitializeMenus()
  {
    MainDisplay.Add(new DebugMenu());

    MainDisplay.Add(new SettingsMenu());

    MainDisplay.Add(new ManualChartViewer());
    RightDisplay.Add(new POIBrowser());
    BottomDisplay.Add(new DocumentSelector());
  }

  private void InitializeDependencies()
  {
    MainConfigManager = new MainConfigManager(Storage);
    StarBridger = new StarBridgerManager();
    Theme = new ThemeManager();
    Ecam = new EcamManager();
    EcamMenuSelector = new MenuSelector();
    NavigationManager = new NavigationManager();
    ManualChartsManager = new ManualChartsManager();

    DependencyContainer.Cache(Resources);

    DependencyContainer.Cache(StarBridger);
    DependencyContainer.Cache(MainConfigManager);
    DependencyContainer.Cache(Theme);
    DependencyContainer.Cache(Ecam);
    DependencyContainer.Cache(EcamMenuSelector);
    DependencyContainer.Cache(NavigationManager);
    DependencyContainer.Cache(ManualChartsManager);

    DependencyContainer.Inject(StarBridger);
    DependencyContainer.Inject(Theme);
    DependencyContainer.Inject(NavigationManager);
    DependencyContainer.Inject(ManualChartsManager);
  }

  protected override void Update()
  {
    Ecam.Update();
    Theme.Update();
    base.Update();
  }

  protected override void LoadComplete()
  {
    StarBridger.StartClientAsync();
  }

  private void InitializeStorage()
  {
    Storage = Host.Storage;
    DependencyContainer.Cache(Scheduler);
    DependencyContainer.CacheAs(Storage);

    StorageBackedResourceStore storage = new(Storage);
    Resources.AddStore(storage);
    Resources.AddStore(new DllResourceStore(typeof(GameResources).Assembly));
    Resources.AddStore(new OnlineStore());

    IResourceStore<TextureUpload> textureLoaderStore = Host.CreateTextureLoaderStore(Resources);

    Textures.AddStore(new TextureStore(Host.Renderer, textureLoaderStore));

    LargeTextureStore largeTextures = new(Host.Renderer, textureLoaderStore, manualMipmaps:false);
    DependencyContainer.Cache(largeTextures);

    FontStore scaleAdjustedFontStore = new(null, null, 200);
    Fonts.AddStore(scaleAdjustedFontStore);

    AddFont(Resources, @"Fonts/Nunito/Black/Nunito_Black", scaleAdjustedFontStore);
    AddFont(Resources, @"Fonts/Nunito/Bold/Nunito_Bold", scaleAdjustedFontStore);
    AddFont(Resources, @"Fonts/Nunito/Regular/Nunito_Regular", scaleAdjustedFontStore);
    AddFont(Resources, @"Fonts/Nunito/Light/Nunito_Light", scaleAdjustedFontStore);

    AddFont(Resources, "Fonts/Phosphor/regular/Phosphor", scaleAdjustedFontStore);
    AddFont(Resources, "Fonts/Phosphor/thin/Phosphor-Thin", scaleAdjustedFontStore);
    AddFont(Resources, "Fonts/Phosphor/light/Phosphor-Light", scaleAdjustedFontStore);
    AddFont(Resources, "Fonts/Phosphor/bold/Phosphor-Bold", scaleAdjustedFontStore);
    AddFont(Resources, "Fonts/Phosphor/fill/Phosphor-Fill", scaleAdjustedFontStore);
    AddFont(Resources, "Fonts/Phosphor/duotone/Phosphor-Duotone", scaleAdjustedFontStore);
  }

  protected override bool OnKeyDown(KeyDownEvent e)
  {
    bool res = base.OnKeyDown(e);

    switch (e.Key)
    {
      case osuTK.Input.Key.F12:
        Ecam.ForcedMenu = Ecam.ForcedMenu == Ecam.GetMenu(nameof(DebugMenu)) ? null : Ecam.GetMenu(nameof(DebugMenu));
        return true;
    }

    return res;
  }
}