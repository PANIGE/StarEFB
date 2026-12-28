using osu.Framework.Allocation;
using osu.Framework.Threading;
using StarBridger.Contracts.Enums;
using StarBridger.SDK;
using StarBridger.SDK.Enums;
using StarEFB.App.Configuration;
using StarEFB.App.Enums.System;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace StarEFB.App.Managers;

public partial class StarBridgerManager : IDependencyInjectionCandidate
{
  [Resolved]
  private Scheduler MainScheduler { get; set; }

  public StarBridgerClient Client { get; private set; }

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
    bool online = config.Get<bool>(MainSettings.UseOnline);
    StarBridgerClientOptions options;

    if (online)
    {
      options = new()
      {
        Endpoint = new Uri(config.Get<string>(MainSettings.OnlineUri)),
        Intents = Intents.All,
        Mode = ConnectionMode.Remote
      };
    }
    else
    {
      options = new()
      {
        Intents = Intents.All,
        Mode = ConnectionMode.Local
      };
    }

    Client = new StarBridgerClient(options);

    Client.Context.GameConnectionUpdated += c => MainScheduler.Add(() =>
      {
        TelemetryState = c.Status;
        TelemetryStateChanged?.Invoke(c.Status, c.LastError);
      });
    // If we receive any form of connection state, it's the signal we are fully connected
  }

  private async Task RunAsync(CancellationToken cancellation)
  {
    ConnectionState = StarBridgerClientState.Connecting;
    try
    {
      await Client.RunAsync(cancellation);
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

  public void Update()
  {
    if (ConnectionState == StarBridgerClientState.Connecting && Client.IsConnected)
      ConnectionState = StarBridgerClientState.Connected;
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
  }
}
