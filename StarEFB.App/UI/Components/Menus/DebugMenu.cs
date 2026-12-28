
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Threading;
using osuTK;
using StarBridger.Contracts.Telemetry;
using StarBridger.Contracts.Telemetry.Game.v1;
using StarBridger.SDK.Controllers;
using StarEFB.App.Constants;
using StarEFB.App.Managers;
using StarEFB.App.UI.Components.Base;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using static System.Collections.Specialized.BitVector32;

namespace StarEFB.App.UI.Components.Menus.Debug;

public partial class DebugMenu : EcamMenu
{
  public override string MenuID => nameof(DebugMenu);
  public override double GetCurrentWeight()
  {
    return 0;
  }

  [Resolved]
  private StarBridgerManager StarBridgerManager { get; set; } = null!;

  [Resolved]
  private Scheduler MainScheduler { get; set; } = null!;

  private readonly Dictionary<string, TitleValuePair> _fields = new();
  private readonly Dictionary<string, List<TitleValuePair>> _sections = new();

  private readonly ScrollableSection _scroll = new() { RelativeSizeAxes = Axes.Both };

  private readonly FillFlowContainer<Drawable> _layout = new()
  {
    RelativeSizeAxes = Axes.X,
    AutoSizeAxes = Axes.Y,
    Direction = FillDirection.Vertical,
  };

  [BackgroundDependencyLoader]
  private void Load()
  {
    RelativeSizeAxes = Axes.Both;

    AddInternal(_scroll);

    // Generate the complete UI from the SDK contracts.
    RegisterContract<StarCitizenConnectionInfo>(nameof(TelemetryContext.GameConnection));

    RegisterContract<ActorTelemetry>(nameof(TelemetryContext.Actor));

    RegisterContract<VehicleTelemetry>(nameof(TelemetryContext.Vehicle));

    RegisterContract<WeaponsTelemetry>(nameof(TelemetryContext.Weapons));

    BuildSegments();

    _scroll.Add(_layout);

    BindEvents();
  }

  private void RegisterContract<T>(string name)
  {
    RegisterProperties(typeof(T), name, name, 0);
  }

  private static bool IsTelemetryObject(Type type)
  {
    type = Nullable.GetUnderlyingType(type) ?? type;

    return type.IsClass
        && type.Namespace == typeof(ActorTelemetry).Namespace
        && type != typeof(string);
  }

  private void RegisterProperties(
    Type type,
    string path,
    string section,
    int depth)
  {
    foreach (PropertyInfo property in GetProperties(type))
    {
      Type propertyType = property.PropertyType;
      string propertyPath = $"{path}.{property.Name}";

      if (IsTelemetryObject(propertyType))
      {
        string childSection = depth == 0
            ? propertyPath
            : section;

        RegisterProperties(
            propertyType,
            propertyPath,
            childSection,
            depth + 1);

        continue;
      }

      string label = propertyPath[(section.Length + 1)..];

      TitleValuePair row = new(label, "N/A")
      {
        RelativeSizeAxes = Axes.X,
        Height = 26
      };

      _fields.Add(propertyPath, row);

      if (!_sections.TryGetValue(section, out List<TitleValuePair> rows))
        _sections.Add(section, rows = new());

      rows.Add(row);
    }
  }

  private void BuildSegments()
  {
    foreach ((string name, List<TitleValuePair> rows) in _sections)
    {
      Segment segment = new()
      {
        Raised = true,
        Height = 40 + rows.Count * 30,
        Margin = new MarginPadding
        {
          Left = 10,
          Vertical = 10,
        }
      };

      segment.OnUpdate += _ => segment.Width = DrawWidth - 30;

      FillFlowContainer<Drawable> content = new()
      {
        RelativeSizeAxes = Axes.Both,
        Direction = FillDirection.Vertical,
        Padding = new MarginPadding(10),
        Spacing = new Vector2(0, 4)
      };

      // Section heading.
      TitleValuePair heading = new(name, "")
      {
        RelativeSizeAxes = Axes.X,
        Height = 26
      };
      content.Add(heading);

      heading.SpriteTextTitle.Font = FontConstants.DefaultFont.With(size: 18, weight: "Bold");

      foreach (TitleValuePair row in rows)
        content.Add(row);

      segment.Add(content);
      _layout.Add(segment);
    }
  }

  private void BindEvents()
  {
    TelemetryContext context = StarBridgerManager.Client.Context;

    context.GameConnectionUpdated += data =>
        Dispatch(nameof(TelemetryContext.GameConnection), data);

    context.ActorUpdated += data =>
        Dispatch(nameof(TelemetryContext.Actor), data);

    context.VehicleUpdated += data =>
        Dispatch(nameof(TelemetryContext.Vehicle), data);

    context.WeaponsUpdated += data =>
        Dispatch(nameof(TelemetryContext.Weapons), data);

    // Populate with snapshots already held by the SDK.
    if (context.GameConnection is { } connection)
      Dispatch(nameof(TelemetryContext.GameConnection), connection);

    if (context.Actor is { } actor)
      Dispatch(nameof(TelemetryContext.Actor), actor);

    if (context.Vehicle is { } vehicle)
      Dispatch(nameof(TelemetryContext.Vehicle), vehicle);

    if (context.Weapons is { } weapons)
      Dispatch(nameof(TelemetryContext.Weapons), weapons);
  }

  private void Dispatch<T>(string name, T telemetry)
  {
    // SDK events may arrive from a background thread.
    MainScheduler.Add(() =>
        RefreshProperties(typeof(T), telemetry, name));
  }

  private void RefreshProperties(
    Type type,
    object? instance,
    string path)
  {
    // Null means that no nested telemetry is available.
    // Avoid exploring an object graph that doesn't exist.
    if (instance == null)
      return;

    foreach (PropertyInfo property in GetProperties(type))
    {
      string propertyPath = $"{path}.{property.Name}";
      object? value = property.GetValue(instance);

      if (IsTelemetryObject(property.PropertyType))
      {
        RefreshProperties(
            property.PropertyType,
            value,
            propertyPath);

        continue;
      }

      if (!_fields.TryGetValue(propertyPath, out TitleValuePair? row))
        continue;

      string formatted = FormatValue(value);

      if (row.Value != formatted)
        row.Value = formatted;
    }
  }

  private static PropertyInfo[] GetProperties(Type type)
  {
    return type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
          .Where(p => p.CanRead &&
                      p.GetIndexParameters().Length == 0)
          .ToArray();
  }

  private static bool IsLeaf(Type type)
  {
    type = Nullable.GetUnderlyingType(type) ?? type;

    return type.IsPrimitive ||
           type.IsEnum ||
           type.IsArray ||
           type == typeof(string) ||
           type == typeof(decimal) ||
           type == typeof(Guid) ||
           type == typeof(DateTime) ||
           type == typeof(DateTimeOffset) ||
           type == typeof(TimeSpan);
  }

  private static string FormatValue(object? value)
  {
    if (value == null)
      return "N/A";

    if (value is string text)
      return text;

    if (value is IEnumerable items)
    {
      return string.Join(", ",items.Cast<object?>().Select(FormatValue));
    }

    if (value is IFormattable formattable)
      return formattable.ToString(null, CultureInfo.InvariantCulture);

    return value.ToString() ?? "N/A";
  }
}
