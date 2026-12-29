using osu.Framework.Graphics.Sprites;
using StarEFB.App.Constants;
using StarEFB.App.Managers.Charts;
using StarEFB.App.UI.Components.Base;
using StarEFB.App.UI.Components.Menus.ChartViewing.Components.POIBrowser;
using StarEFB.App.Utils;
using StarEFB.Navigation;
using StarEFB.Navigation.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace StarEFB.App.UI.Components.Menus.ChartViewing.Components.POIBrowser;

public partial class POIBrowser : EcamSubmenu<ManualChartViewer>
{
  [Resolved]
  private ManualChartsManager Manager { get; set; }
  [Resolved]
  private NavigationManager Navigation { get; set; }
  private NavigationDatabase Database => Navigation?.Database ?? throw new InvalidOperationException("Object is not loaded and therfore can't access Navigation Database");

  private NavigationNode? CurrentNode { get; set; } = null;

  [BackgroundDependencyLoader]
  private void Load()
  {
    Refresh();

    Manager.CurrentPOI.ValueChanged += b =>
    {
      if (b.NewValue == null)
        return;

      if (CurrentNode?.Id == b.NewValue.ParentId)
        return;

      CurrentNode = b.NewValue.ParentId == null
          ? null
          : Database.GetNode(b.NewValue.ParentId);

      Refresh();
    };
  }

  private void Refresh()
  {
    ClearInternal();

    int offset = 5;

    if (CurrentNode != null)
    {
      HierarchyHeader header = new()
      {
        Location = CurrentNode.Name,
      };
      header.OnBackClicked += () =>
      {
        if (CurrentNode.ParentId == null)
          CurrentNode = null;
        else
          CurrentNode = Database.GetNode(CurrentNode.ParentId);

        Refresh();
      };

      AddInternal(header);

      offset = 45;
    }

    ScrollableSection values = new()
    {
      Margin = new MarginPadding() { Top = offset, Horizontal = 5, },
    };

    FillFlowContainer content = new()
    {
      Direction = FillDirection.Vertical,
      RelativeSizeAxes = Axes.X,
      AutoSizeAxes = Axes.Y,
      Spacing = new Vector2(0, 5)
    };

    values.DockWithInsets();

    values.Add(content);

    foreach (Drawable child in GenerateDrawables())
    {
      content.Add(child);
    }

    AddInternal(values);
  }

  private IEnumerable<Drawable> GenerateDrawables()
  {
    foreach (NavigationNode node in
        Database.GetChildren(CurrentNode?.Id))
    {
      switch (node)
      {
        case PointOfInterest poi:
          {
            POIDrawable drawable = new(poi);

            drawable.Clicked += () =>
                Manager.SelectPOI(poi);

            drawable.SubClicked += () =>
                NavigateTo(poi);

            yield return drawable;
            break;
          }

        case NavigationFolder folder
            when Database.GetDocuments(folder.Id).Any():
          {
            DocumentDrawable drawable = new(folder);

            drawable.Clicked += () => Manager.SelectDocument(Database.GetDocuments(folder.Id).First());

            drawable.SubClicked += () =>
                NavigateTo(folder);

            yield return drawable;
            break;
          }

        case NavigationFolder folder:
          {
            FolderDrawable drawable = new(folder);

            drawable.Clicked += () =>
                NavigateTo(folder);

            yield return drawable;
            break;
          }
      }
    }
  }

  private void NavigateTo(NavigationNode node)
  {
    if (node.Id != CurrentNode?.Id)
    {
      CurrentNode = node;
      Refresh();
    }
  }

  private IEnumerable<NavigationNode> GetCurrentAvailableNodes()
  {
    if (CurrentNode == null)
      return Database.Roots;

    return Database.GetChildren(CurrentNode.Id);
  }
}
