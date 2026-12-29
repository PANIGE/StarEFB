using osu.Framework.Bindables;
using StarEFB.App.Managers.System;
using StarEFB.App.UI.Components.Menus.ChartViewing;
using StarEFB.Navigation;
using StarEFB.Navigation.Models;
using System.Linq;

namespace StarEFB.App.Managers.Charts;

public partial class ManualChartsManager : IDependencyInjectionCandidate
{
  public Bindable<PointOfInterest?> CurrentPOI { get; } = new();

  public Bindable<NavigationDocument?> CurrentDocument { get; } = new();

  public Bindable<DocumentPage?> CurrentPage { get; } = new();

  [Resolved]
  private NavigationManager Navigation { get; set; }
  private NavigationDatabase Database => Navigation?.Database ?? throw new InvalidOperationException("Object is not loaded and therfore can't access Navigation Database");

  [Resolved]
  private EcamManager Ecam { get; set; }

  public void SelectPOI(PointOfInterest poi, bool forceOpen = false)
  {
    if (CurrentPOI.Value != poi)
    {
      CurrentPOI.Value = poi;

      NavigationDocument document = Database.GetDocuments(poi.Id).FirstOrDefault();

      CurrentDocument.Value = document;
      CurrentPage.Value = document?.Pages.FirstOrDefault();
    }

    RaiseIfRequested(forceOpen);
  }

  public void SelectDocument(NavigationDocument document, bool forceOpen = false)
  {
    if (CurrentDocument.Value != document)
    {
      if (CurrentPOI.Value?.Id != document.OwnerId)
      {
        CurrentPOI.Value =
            Database.GetPointOfInterest(document.OwnerId);
      }

      CurrentDocument.Value = document;
      CurrentPage.Value = document.Pages.FirstOrDefault();
    }

    RaiseIfRequested(forceOpen);
  }

  public void SelectPage(NavigationDocument document, DocumentPage page, bool forceOpen = false)
  {
    if (!document.Pages.Contains(page))
      throw new ArgumentException("Page does not belong to the document.");

    if (CurrentPOI.Value?.Id != document.OwnerId)
    {
      CurrentPOI.Value = Database.GetPointOfInterest(document.OwnerId);
    }

    CurrentDocument.Value = document;
    CurrentPage.Value = page;

    RaiseIfRequested(forceOpen);
  }

  private void RaiseIfRequested(bool forceOpen)
  {
    if (forceOpen)
      Ecam.ForcedMenu = Ecam.GetMenu(nameof(ManualChartViewer));
  }
}
