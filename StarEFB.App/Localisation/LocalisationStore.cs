using osu.Framework.Extensions;
using osu.Framework.Localisation;
using osu.Framework.Logging;
using StarEFB.App.Enums.System;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace StarEFB.App.Localisation;

public class LocalisationStore : ILocalisationStore
{
  public Language Language { get; }
  public bool Initilized { get; }
  public string Path => $"DeltaDash.Game.Localisation.Resources.{Language}";
  public ResourceManager ResourceManager => field ??= new ResourceManager(Path, Assembly.GetExecutingAssembly());

  public LocalisationStore(Language language)
  {
    Language = language;
    EffectiveInterfaceCulture = new CultureInfo(language.ToString());
    EffectiveCulture = CultureInfo.InvariantCulture;

    if (Assembly.GetExecutingAssembly() is
      { } assembly && assembly.GetManifestResourceNames().Contains(Path + ".resources"))
      Initilized = true;
    else
      Logger.Log($"Failed to load localisation for {Language.GetDescription()}. Ressource not present in game.", LoggingTarget.Runtime, LogLevel.Error);
  }

  public void Dispose()
  {
  }

  public string Get(string name)
  {
    // The EN_GB language is set as the fallback language, therefore return null here for EN_GB to force a fallback lookup.
    return Initilized && Language != Language.EN_GB ? ResourceManager.GetString(name) : null;
  }

  public Task<string> GetAsync(string name, CancellationToken cancellationToken = new CancellationToken())
  {
    return Task.Run(() => Get(name), cancellationToken);
  }

  public Stream GetStream(string name)
  {
    return new MemoryStream(Encoding.UTF8.GetBytes(Get(name)));
  }

  public IEnumerable<string> GetAvailableResources()
  {
    throw new NotImplementedException();
  }

  public CultureInfo EffectiveCulture { get; }

  public CultureInfo EffectiveInterfaceCulture { get; }
}