using osu.Framework.Allocation;
using osu.Framework.Threading;
using StarBridger.Contracts.Enums;
using StarBridger.Telemetry;
using StarEFB.App.Enums.System;
using StarEFB.App.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace StarEFB.App.Managers;

public partial class StarBridgerManager : IDependencyInjectionCandidate
{
  [Resolved]
  private Scheduler MainScheduler { get; set; }

  public StarCitizenTelemetryService Client { get; private set; }

  public CancellationTokenSource CancellationTokenSource { get; private set; }
  public StarBridgerClientState ConnectionState 
  { 
    get; 
    private set
    {
      if (value == field)
        return;

      field = value;
      MainScheduler.Add(() => ConnectionStateChanged?.Invoke(value));
    }
  }
  public StarCitizenConnectionStatus TelemetryState { get; private set; }
  public event Action<StarBridgerClientState> ConnectionStateChanged;
  public event Action<StarCitizenConnectionStatus, string?> TelemetryStateChanged;

  public event EventHandler<Exception> ExceptionRaised;

  [BackgroundDependencyLoader]
  private void Load(MainConfigManager config)
  {
    Client = new StarCitizenTelemetryService(new OsuFrameworkLogger<StarCitizenTelemetryService>(), config.GetApiKey);

    Client.Connection.Subscribe(c => MainScheduler.Add(() =>
      {
        TelemetryState = c.Status;
        TelemetryStateChanged?.Invoke(c.Status, c.LastError);
      }));
  }

  private async Task RunAsync(CancellationToken cancellation)
  {
    ConnectionState = StarBridgerClientState.Connecting;
    try
    {
      await Client.StartAsync(cancellation);
      if (Client.ExecuteTask is { } executeTask)
        await executeTask;
      ConnectionState = StarBridgerClientState.Disconnected;
    }
    catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
    {
      ConnectionState = StarBridgerClientState.Disconnected;
      // Normal shutdown.
    }
    catch (Exception e)
    {
      MainScheduler.Add(() => ExceptionRaised?.Invoke(Client, e));
      ConnectionState = StarBridgerClientState.Faulted;
    }
  }

  public async Task StartClientAsync(CancellationToken token=default)
  {
    if (ConnectionState is not (
        StarBridgerClientState.Disconnected or
        StarBridgerClientState.Faulted))
      return;

    using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(token);
    CancellationTokenSource = cts;

    try
    {
      await RunAsync(cts.Token);
    }
    finally
    {
      if (ReferenceEquals(CancellationTokenSource, cts))
        CancellationTokenSource = null;
    }
  }

  public async Task StopClientAsync()
  {
    if (CancellationTokenSource is { IsCancellationRequested: false } cts)
      await cts.CancelAsync();

    await Client.StopAsync(CancellationToken.None);
  }
}
