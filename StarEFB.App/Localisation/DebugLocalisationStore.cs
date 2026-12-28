using osu.Framework.Localisation;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace StarEFB.App.Localisation;

public class DebugLocalisationStore : ILocalisationStore
{
  public DebugLocalisationStore()
  {
    EffectiveCulture = CultureInfo.InvariantCulture;
    EffectiveInterfaceCulture = CultureInfo.InvariantCulture;
  }

  public void Dispose()
  {
  }

  public string Get(string name)
  {
    return name.Split('.').Last();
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