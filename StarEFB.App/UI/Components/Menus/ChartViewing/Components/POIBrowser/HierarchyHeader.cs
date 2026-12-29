using osu.Framework.Graphics.Sprites;
using StarEFB.App.Constants;
using StarEFB.App.UI.Components.Base;
using StarEFB.App.Utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace StarEFB.App.UI.Components.Menus.ChartViewing.Components.POIBrowser;

public partial class HierarchyHeader : Segment
{
  public event Action OnBackClicked;
  public string Location { get; init; }
  public HierarchyHeader()
  {
    Width = 170;
    Height = 35;
    Anchor = Anchor.TopCentre;
    Origin = Anchor.TopCentre;
    Y = 5;
  }

  [BackgroundDependencyLoader]
  private void Load()
  {
    ActionButton backbutton = new()
    {
      Icon = FontAwesome.Solid.ChevronLeft,
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft,
      X = 2.5f,
    };

    backbutton.Action += () => OnBackClicked?.Invoke();

    AutoScrollContainer titleScroll = new()
    {
      Width = Width - 35,
      Height = 35,
      X = 35,
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft,
    };

    SpriteText title = new()
    {
      Text = Location,
      Font = FontConstants.DefaultBold.With(size: 20),
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft,
      Y = 3.5f,
    };

    titleScroll.Add(title);

    AddSkinningAction(s => title.Colour = s.GetPalette().Text);

    AddInternal(titleScroll);
    AddInternal(backbutton);
  }
}
