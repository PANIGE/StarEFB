using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Input.Events;
using osuTK.Input;
using StarEFB.App.Constants;
using StarEFB.App.Localisation.Strings.Menus;
using StarEFB.App.Managers.Charts;
using StarEFB.App.UI.Components.Base;
using StarEFB.App.UI.Components.EcamMenuSelector.Components;
using StarEFB.App.UI.Components.Menus.ChartViewing.Components;
using StarEFB.App.Utils;
using StarEFB.Navigation;
using StarEFB.Navigation.Models;
using System;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading;

namespace StarEFB.App.UI.Components.Menus.ChartViewing;

public partial class ManualChartViewer : EcamMenu
{
  [Resolved]
  private LargeTextureStore Textures { get; set; }
  [Resolved]
  private NavigationManager NavigationManager { get; set; }
  [Resolved]
  private ManualChartsManager Manager { get; set; }

  private Box Separator => new()
  {
    RelativeSizeAxes = Axes.Y,
    Height = 0.7f,
    Width = 1,
    Alpha = 0.5f,
    Anchor = Anchor.CentreLeft,
    Origin = Anchor.CentreLeft,
  };

  private bool _inverted = false;
  private Segment _toolbar;
  private Segment _pagebar;
  private SpriteText _paginationText;
  private const float MIN_ZOOM = 0.5f;
  private const float MAX_ZOOM = 5.0f;
  private const float ZOOM_STEP = 0.15f;
  private const float ROTATION_STEP = 45f;

  private int _currentPage = 0;
  private int _maxPage = 0;

  private Container<DocumentSprite> DocumentContainer { get; } = new Container<DocumentSprite>
  {
    RelativeSizeAxes = Axes.Both,
    Depth = 0,
    Anchor = Anchor.Centre,
    Origin = Anchor.Centre,
  };

  private CancellationTokenSource LoadCancellation { get; set; }

  private DocumentSprite Sprite { get; set; }
  private LoadingSpinner Loading { get; } = new LoadingSpinner
  {
    Size = new Vector2(50),
    Anchor = Anchor.Centre,
    Origin = Anchor.Centre,
    Alpha = 0,
    Depth = 1,
  };

  protected override MenuSelectorButton SelectorButton { get; } = new ()
  {
    Icon = Phosphor.Duotone.Globe,
    Text = ChartsStrings.Charts,
  };

  [BackgroundDependencyLoader]
  private void Load()
  {
    Masking = true;
    AddInternal(Loading);
    AddInternal(DocumentContainer);
    AddInternal(_toolbar = GenerateTopbar());
    AddInternal(_pagebar = GeneratePagebar());

    Manager.CurrentPage.ValueChanged += value =>
    {
      if (value.OldValue != value.NewValue)
        LoadDocument(value.NewValue);

      _currentPage = Manager.CurrentDocument?.Value.Pages.IndexOf(value.NewValue) + 1 ?? 0;
    };

    Manager.CurrentDocument.ValueChanged += value => _maxPage = value.NewValue?.Pages.Length ?? 0;

    OnLoadComplete += _ =>
    {
      NavigationDocument document = NavigationManager.Database.GetDocument(NavigationManager.Database.Search("levski").First().DocumentIds.First());

      Manager.SelectDocument(document, true);
    };
  }

  private Segment GeneratePagebar()
  {
    Segment container = new()
    {
      Raised = true,
      Height = 35,
      Depth = -1,
      X = 5,
      Y = 5,
    };

    FillFlowContainer content = new()
    {
      Direction = FillDirection.Horizontal,
      AutoSizeAxes = Axes.Both,
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft,
      Spacing = new Vector2(10, 0),
      Padding = new MarginPadding() { Horizontal = 5 }
    };

    container.OnUpdate += _ => container.Width = content.DrawWidth + 10;

    ActionButton previousPageButton = new()
    {
      Icon = Phosphor.Duotone.ArrowLeft,
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft,
    };

    previousPageButton.OnUpdate += _ =>
    {
      bool isEnabled = _currentPage > 1;

      if (previousPageButton.Enabled.Value != isEnabled)
        previousPageButton.Enabled.Value = isEnabled;
    };

    previousPageButton.Action += PreviousPage;

    _paginationText = new SpriteText
    {
      Font = FontConstants.DefaultLight.With(size: 20),
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft,
      Text = "0/0"
    };

    _paginationText.OnUpdate += _ => _paginationText.Text = $"{_currentPage}/{_maxPage}";

    AddSkinningAction(s => _paginationText.Colour = s.GetPalette().Text);

    ActionButton nextPageButton = new()
    {
      Icon = Phosphor.Duotone.ArrowRight,
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft,
    };

    nextPageButton.Action += NextPage;

    nextPageButton.OnUpdate += _ =>
    {
      bool isEnabled = _currentPage < _maxPage;

      if (nextPageButton.Enabled.Value != isEnabled)
        nextPageButton.Enabled.Value = isEnabled;
    };

    content.Add(previousPageButton);
    content.Add(_paginationText);
    content.Add(nextPageButton);

    container.Add(content);

    return container;
  }

  private void NextPage()
  {
    if (_currentPage == _maxPage)
      return;

    DocumentPage nextPage = Manager.CurrentDocument.Value.Pages[_currentPage]; //is already +1 thanks to it "humanized"
    Manager.SelectPage(Manager.CurrentDocument.Value, nextPage);
  }

  private void PreviousPage()
  {
    if (_currentPage == 1)
      return;

    DocumentPage nextPage = Manager.CurrentDocument.Value.Pages[_currentPage-2]; // same as upper
    Manager.SelectPage(Manager.CurrentDocument.Value, nextPage);
  }

  private Segment GenerateTopbar()
  {
    Segment container = new()
    {
      Raised = true,
      Height = 35,
      Anchor = Anchor.TopRight,
      Origin = Anchor.TopRight,
      Depth = -1,
      X = -5,
      Y = 5,
    };
    FillFlowContainer content = new()
    {
      Direction = FillDirection.Horizontal,
      AutoSizeAxes = Axes.Both,
      Anchor = Anchor.CentreLeft,
      Origin = Anchor.CentreLeft,
      Spacing = new Vector2(10, 0),
      Padding = new MarginPadding() {  Horizontal = 5 }
    };
    content.OnUpdate += _ => container.Width = content.DrawWidth;

    ActionButton zoomIn = new()
    {
      Icon = Phosphor.Duotone.MagnifyingGlassPlus,
    };

    zoomIn.Action += () => DocumentContainer.Scale = new Vector2(Math.Clamp(DocumentContainer.Scale.X + ZOOM_STEP, MIN_ZOOM, MAX_ZOOM));

    ActionButton zoomOut = new()
    {
      Icon = Phosphor.Duotone.MagnifyingGlassMinus,
    };

    zoomOut.Action += () => DocumentContainer.Scale = new Vector2(Math.Clamp(DocumentContainer.Scale.X - ZOOM_STEP, MIN_ZOOM, MAX_ZOOM));

    ActionButton rotateLeft = new()
    {
      Icon = Phosphor.Duotone.ArrowCounterClockwise,
    };

    rotateLeft.Action += () => DocumentContainer.Rotation -= ROTATION_STEP;

    ActionButton rotateRight = new()
    {
      Icon = Phosphor.Duotone.ArrowClockwise,
    };

    rotateRight.Action += () => DocumentContainer.Rotation += ROTATION_STEP;

    ActionButton fitInView = new()
    {
      Icon = Phosphor.Duotone.ArrowsOut,
    };

    fitInView.Action += () =>
    {
      DocumentContainer.Position = Vector2.Zero;
      DocumentContainer.Scale = Vector2.One;
      DocumentContainer.Rotation = 0f;
    };

    ToggleButton lightsOn = new()
    {
      Icon = Phosphor.Duotone.Lightbulb,
    };

    lightsOn.OnLoadComplete += _ => lightsOn.Current.Value = !_inverted;
    lightsOn.Current.ValueChanged += value =>
    {
      _inverted = !value.NewValue;
      Sprite?.Inverted.Value = _inverted;
    };

    content.Add(lightsOn);
    content.Add(fitInView);
    content.Add(Separator);
    content.Add(rotateLeft);
    content.Add(rotateRight);
    content.Add(Separator);
    content.Add(zoomOut);
    content.Add(zoomIn);

    container.Add(content);

    return container;
  }

  private void LoadDocument(DocumentPage page)
  {
    DocumentContainer.Position = Vector2.Zero;
    DocumentContainer.Scale = Vector2.One;
    DocumentContainer.Rotation = 0f;
    _toolbar.FadeOut();
    _pagebar.FadeOut();

    LoadCancellation?.Cancel();
    LoadCancellation?.Dispose();

    Sprite?.Expire();

    if (page == null)
      return;

    LoadCancellation = new CancellationTokenSource();
    CancellationToken token = LoadCancellation.Token;

    
    Loading.Show();

    LoadComponentAsync(new DocumentSprite(page), loaded =>
    {
      if (token.IsCancellationRequested)
      {
        loaded.Expire();
        return;
      }

      Loading.Hide();

      Sprite = loaded;
      Sprite.Inverted.Value = _inverted;

      DocumentContainer.Add(Sprite);
      loaded.FadeInFromZero(200);
      _toolbar.FadeInFromZero(200);
      _pagebar.FadeInFromZero(200);
    });
  }

  protected override bool OnScroll(ScrollEvent e)
  {
    Vector2 localMousePos = DocumentContainer.ToLocalSpace(e.ScreenSpaceMousePosition);

    float oldScale = DocumentContainer.Scale.X;
    float newScale = Math.Clamp(oldScale + e.ScrollDelta.Y * ZOOM_STEP * oldScale, MIN_ZOOM, MAX_ZOOM);

    if (Math.Abs(newScale - oldScale) < 0.0001f)
      return base.OnScroll(e);

    DocumentContainer.Scale = new Vector2(newScale);
    

    Vector2 newParentPos = ToLocalSpace(DocumentContainer.ToScreenSpace(localMousePos));
    DocumentContainer.Position += e.MousePosition - newParentPos;

    return true;
  }

  protected override bool OnDragStart(DragStartEvent e)
  {
    return e.Button == MouseButton.Left;
  }

  protected override void OnDrag(DragEvent e)
  {
    if (e.ShiftPressed)
    {
      Vector2 pivot = e.MouseDownPosition;

      Vector2 prevVector = e.LastMousePosition - pivot;
      Vector2 currVector = e.MousePosition - pivot;

      if (prevVector.LengthSquared < 100f || currVector.LengthSquared < 100f)
        return;

      float prevAngle = MathF.Atan2(prevVector.Y, prevVector.X);
      float currAngle = MathF.Atan2(currVector.Y, currVector.X);

      float deltaDegrees = (currAngle - prevAngle) * (180f / MathF.PI);

      if (deltaDegrees > 180f)
        deltaDegrees -= 360f;
      if (deltaDegrees < -180f)
        deltaDegrees += 360f;

      Vector2 localPivot = DocumentContainer.ToLocalSpace(ToScreenSpace(pivot));
      DocumentContainer.Rotation += deltaDegrees;
      Vector2 newParentPivot = ToLocalSpace(DocumentContainer.ToScreenSpace(localPivot));
      DocumentContainer.Position += pivot - newParentPivot;
    }
    else
    {
      DocumentContainer.Position += e.Delta;
    }
  }

  public override double GetCurrentWeight()
  {
    // The manual is a user only menu. a duplicate called AutomaticChartViewing for Candidating Automatic viewing
    // as for not force automations on user walktrhough
    return 0; 
  }
}
