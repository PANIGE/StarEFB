using osu.Framework;
using osu.Framework.Allocation;
using osu.Framework.Configuration;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Textures;
using osu.Framework.IO.Stores;
using osu.Framework.Localisation;
using osu.Framework.Platform;
using osuTK;
using osuTK.Graphics;
using StarBridger.Contracts.Enums;
using StarBridger.SDK;
using StarBridger.SDK.Enums;
using StarEFB.App.Configuration;
using StarEFB.App.Enums.System;
using StarEFB.App.Localisation;
using StarEFB.App.Managers;
using StarEFB.App.UI.Components.Base;
using StarEFB.App.UI.Components.Menus;
using StarEFB.App.UI.Components.Menus.Debug;
using StarEFB.App.Utils;
using StarEFB.Ressources;
using System;
using System.Reflection;

namespace SampleGame;

public partial class GameBase : Game
{
  protected override Container<Drawable> Content { get; }
  protected DependencyContainer DependencyContainer { get; private set; }
  protected MainConfigManager MainConfigManager { get; private set; }
  protected StarBridgerManager StarBridger { get; private set; }
  protected ThemeManager Theme { get; private set; }
  protected EcamManager Ecam { get; private set; }
  private Storage Storage { get; set; }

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

    Segment segment = new()
    {
      Depth = 0,
      Margin = new MarginPadding()
      {
        Top = 15, 
        Bottom = 150,
        Left = 150,
        Right = 15
      },
    };
    segment.DockWithInsets();

    InitializeMenus(segment);

    Content.Add(segment);
  }

  private void InitializeMenus(Segment segment)
  {
    segment.Add(new DebugMenu());
  }

  private void InitializeDependencies()
  {
    MainConfigManager = new MainConfigManager(Storage);
    StarBridger = new StarBridgerManager();
    Theme = new ThemeManager();
    Ecam = new EcamManager();

    DependencyContainer.Cache(StarBridger);
    DependencyContainer.Cache(MainConfigManager);
    DependencyContainer.Cache(Theme);
    DependencyContainer.Cache(Ecam);

    DependencyContainer.Inject(StarBridger);
    DependencyContainer.Inject(Theme);
  }

  protected override void Update()
  {
    StarBridger.Update();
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

    IResourceStore<TextureUpload> textureLoaderStore = Host.CreateTextureLoaderStore(storage);

    Textures.AddStore(new LargeTextureStore(Host.Renderer, textureLoaderStore));
    Textures.AddStore(new TextureStore(Host.Renderer, textureLoaderStore));

    DependencyContainer.CacheAs(Resources);

    FontStore scaleAdjustedFontStore = new(null, null, 200);
    Fonts.AddStore(scaleAdjustedFontStore);

    // AddFont(Resources, @"Fonts/Varela/Varela", scaleAdjustedFontStore);
  }
}