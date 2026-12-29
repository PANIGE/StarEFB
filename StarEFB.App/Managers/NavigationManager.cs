using osu.Framework.Allocation;
using osu.Framework.IO.Stores;
using StarEFB.Navigation;
using System.IO;

namespace StarEFB.App.Managers;

public partial class NavigationManager : IDependencyInjectionCandidate
{
  public NavigationDatabase Database { get; private set; } = null!;

  [BackgroundDependencyLoader]
  private void Load(ResourceStore<byte[]> store)
  {
    using Stream stream = store.GetStream("Files/StarEFB.Navigation.json") 
      ?? throw new FileNotFoundException("Navigation database not found.");

    Database = NavigationDatabase.Load(stream);
  }
}
