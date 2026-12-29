using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using osuTK;
using StarBridger.Contracts.Enums;
using StarEFB.App.Constants;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Localisation.Strings;
using StarEFB.App.Managers;
using StarEFB.App.Skinning;
using StarEFB.App.UI.Components.Base;
using StarEFB.App.Utils;
using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;

namespace StarEFB.App.UI.Components.Status;

public partial class StatusBar : SkinnableDrawable
{
  private Guid SubscriberGUID { get; } = Guid.NewGuid();

  // get a throwable separator at each call
  private Box Separator => new()
  {
    Height = Height * 0.7f,
    Width = 1,
    Alpha = 0.5f,
    Anchor = Anchor.CentreLeft,
    Origin = Anchor.CentreLeft,
  };

  private const float HEIGHT = 30;
  private readonly Box _bg = new()
  {
    RelativeSizeAxes = Axes.Both,
    Depth = 1,
  };

  [Resolved]
  private StarBridgerManager Manager { get; set; }

  [BackgroundDependencyLoader]
  private void Load()
  {
    Height = HEIGHT;
    AddInternal(_bg);

    FillFlowContainer leftContainer = new()
    {
      Spacing = new Vector2(5f, 0),
      Direction = FillDirection.Horizontal,
      RelativeSizeAxes = Axes.Y,
      AutoSizeAxes = Axes.X,
    };

    leftContainer.Add(LoadStatusContainer());
    leftContainer.Add(Separator);
    leftContainer.Add(LoadLocationContainer());

    AddInternal(LoadChronoContainer());

    FillFlowContainer rightContainer = new()
    {
      Spacing = new Vector2(5f, 0),
      Direction = FillDirection.Horizontal,
      RelativeSizeAxes = Axes.Y,
      AutoSizeAxes = Axes.X,
      Anchor = Anchor.TopRight,
      Origin = Anchor.TopRight,
    };

    rightContainer.Add(LoadShipContainer());
    rightContainer.Add(Separator);
    rightContainer.Add(LoadTimeContainer());

    AddInternal(leftContainer);
    AddInternal(rightContainer);
  }

  private Container LoadStatusContainer()
  {
    Container container = new()
    {
      RelativeSizeAxes = Axes.Y,
      AutoSizeAxes = Axes.X,
      Margin = new MarginPadding() { Left = 5 }
    };

    Colour4 getColour(StarCitizenConnectionStatus status)
    {
      ThemePalette palette = CurrentTheme.GetPalette();
      return status switch
      {
        StarCitizenConnectionStatus.Disconnected => palette.Danger,
        StarCitizenConnectionStatus.Connecting => palette.Warning,
        StarCitizenConnectionStatus.Connected => palette.Success,
        StarCitizenConnectionStatus.Reconnecting => palette.Warning,
        _ => throw new System.NotImplementedException(),
      };
    }

    IconUsage getIcon(StarCitizenConnectionStatus status)
    {
      ThemePalette palette = CurrentTheme.GetPalette();
      return status switch
      {
        StarCitizenConnectionStatus.Disconnected => FontAwesome.Solid.Plug,
        StarCitizenConnectionStatus.Connecting => FontAwesome.Solid.Link,
        StarCitizenConnectionStatus.Connected => FontAwesome.Solid.Wifi,
        StarCitizenConnectionStatus.Reconnecting => FontAwesome.Solid.Unlink,
        _ => throw new System.NotImplementedException(),
      };
    }

    LocalisableString getStatus(StarCitizenConnectionStatus status)
    {
      ThemePalette palette = CurrentTheme.GetPalette();
      return status switch
      {
        StarCitizenConnectionStatus.Disconnected => StatusStrings.Disconnected,
        StarCitizenConnectionStatus.Connecting => StatusStrings.Connecting,
        StarCitizenConnectionStatus.Connected => StatusStrings.Connected,
        StarCitizenConnectionStatus.Reconnecting => StatusStrings.Reconnecting,
        _ => throw new System.NotImplementedException(),
      };
    }

    StarCitizenConnectionStatus status = StarCitizenConnectionStatus.Disconnected;

   

    SpriteIcon indicationMarker = new()
    {
      Size = new Vector2(HEIGHT * 0.6f),
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft,
      Colour = Colour4.Gray,
      Icon = FontAwesome.Solid.QuestionCircle
    };

    container.Add(indicationMarker);

    SpriteText indicationText = new()
    {
      Font = FontConstants.DefaultFont.With(size: HEIGHT * 0.6f),
      Text = "...",
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft,
      Colour = Colour4.Gray,
      X = HEIGHT*0.6f + 5,
    };

    container.Add(indicationText);

    void setStatus()
    {
      indicationMarker.Colour = getColour(status);
      indicationMarker.Icon = getIcon(status);

      indicationText.Colour = getColour(status);
      indicationText.Text = getStatus(status);
    }

    Manager.Client.Connection.Subscribe(sub =>
    {
      status = sub?.Status ?? StarCitizenConnectionStatus.Disconnected;
      setStatus();
    }, SubscriberGUID);

    AddSkinningAction(_ => setStatus());

    return container;
  }

  private Container LoadLocationContainer()
  {
    Container container = new()
    {
      RelativeSizeAxes = Axes.Y,
      AutoSizeAxes = Axes.X,
    };

    SpriteText indicationText = new()
    {
      Font = FontConstants.DefaultFont.With(size: HEIGHT * 0.6f),
      Text = "...",
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft,
    };

    container.Add(indicationText);

    Manager.Client.Actor.Subscribe(actor => indicationText.Text = actor.State?.Location?.Hierarchy.LastOrDefault()?.DisplayName ?? "Unknown", SubscriberGUID);
    AddSkinningAction(theme => indicationText.Colour = theme.GetPalette().Text);

    return container;
  }

  private Container<Drawable> LoadChronoContainer()
  {
    FlexContainer container = new()
    {
      RelativeSizeAxes = Axes.Y,
      AutoSizeAxes = Axes.X,
      Anchor = Anchor.BottomCentre,
      Origin = Anchor.BottomCentre,
    };

    Box bg = new()
    {
      RelativeSizeAxes = Axes.Both,
      Alpha = 0,
    };

    Stopwatch stopwatch = new();

    string getElapsedTime()
    {
      TimeSpan ts = stopwatch.Elapsed;
      return $" {(int) ts.TotalHours:00}:{ts.Minutes:00}:{ts.Seconds:00}.{ts.Milliseconds:000}";
    }

    SpriteText icon = new()
    {
      Text = FontAwesome.Solid.Stopwatch.Icon.ToString(),
      Font = new FontUsage(FontAwesome.Solid.Stopwatch.Family, size: HEIGHT * 0.6f),
    };

    SpriteText runtime = new()
    {
      Text = "00:00:00",
      Font = FontConstants.DefaultFont.With(size: HEIGHT * 0.6f),
    };

    runtime.OnUpdate += _ => runtime.Text = getElapsedTime();

    TextFlowContainer textFlow = new()
    {
      AutoSizeAxes = Axes.Both,
      Anchor = Anchor.Centre,
      Origin = Anchor.Centre,
      Margin = new MarginPadding(Height * 0.2f)
    };

    textFlow.AddText(icon);
    textFlow.AddText(runtime);

    container.Add(textFlow);
    container.Add(bg);
    container.OnClickEvent += _ => 
    {
      if (stopwatch.IsRunning)
      {
        textFlow.Colour = CurrentTheme.GetPalette().Text;
        stopwatch.Stop();
      }
      else
      {
        textFlow.Colour = CurrentTheme.GetPalette().PrimaryText;
        stopwatch.Start();
      }
    };

    container.OnHoverEvent += _ => bg.FadeTo(0.2f, 100, Easing.Out);
    container.OnHoverLostEvent += _ => bg.FadeOut(100, Easing.Out);

    container.OnRightClickEvent += _ =>
    {
      textFlow.Colour = CurrentTheme.GetPalette().Text;
      stopwatch.Stop();
      stopwatch.Reset();
    };

    AddSkinningAction(theme => textFlow.Colour = stopwatch.IsRunning ? theme.GetPalette().PrimaryText : theme.GetPalette().Text);

    return container;
  }

  private Container LoadShipContainer()
  {
    Container container = new()
    {
      RelativeSizeAxes = Axes.Y,
      AutoSizeAxes = Axes.X,
    };

    SpriteText indicationText = new()
    {
      Font = FontConstants.DefaultFont.With(size: HEIGHT * 0.6f),
      Text = "...",
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft,
    };

    container.Add(indicationText);
    string lastKnown = string.Empty;

    Manager.Client.Vehicle.Subscribe(vehicle =>
    {
      if (vehicle != null && !string.IsNullOrWhiteSpace(vehicle.Name))
      {
        indicationText.Text = vehicle.Name;
        indicationText.Alpha = 1;
        lastKnown = vehicle.Name;
      }
      else
      {
        indicationText.Text = lastKnown;
        indicationText.Alpha = 0.6f;
      }
    }, SubscriberGUID);
    AddSkinningAction(theme => indicationText.Colour = theme.GetPalette().TextMuted);

    return container;
  }

  private Container LoadTimeContainer()
  {
    Container container = new()
    {
      RelativeSizeAxes = Axes.Y,
      AutoSizeAxes = Axes.X,
    };

    string getDateFormat()
    {
      DateTimeOffset now = DateTimeOffset.Now; // Or DateTime.Now

      string localPart = now.ToString("dd MMM yyyy - HH:mm", CultureInfo.InvariantCulture).ToUpperInvariant();
      string utcPart = now.ToUniversalTime().ToString("HH:mm", CultureInfo.InvariantCulture);

      string formatted = $"{localPart}L / {utcPart}Z";
      return formatted;
    }

    SpriteText indicationText = new()
    {
      Font = FontConstants.DefaultFont.With(size: HEIGHT * 0.6f),
      Text = "...",
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft,
      Margin = new MarginPadding()
      {
        Right = 5,
      }
    };

    container.Add(indicationText);

    indicationText.OnUpdate += _ => indicationText.Text = getDateFormat();
    AddSkinningAction(theme => indicationText.Colour = theme.GetPalette().Text);

    return container;
  }

  protected override void ApplyTheme(Theme theme)
  {
    _bg.Colour = theme.GetPalette().Surface;
  }
}
