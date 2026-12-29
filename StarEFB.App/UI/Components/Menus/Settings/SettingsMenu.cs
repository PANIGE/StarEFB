using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.UserInterface;
using osu.Framework.Localisation;
using osuTK;
using StarEFB.App.Constants;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Enums.System;
using StarEFB.App.Localisation.Strings.Menus;
using StarEFB.App.Managers;
using StarEFB.App.UI.Components.Base;
using StarEFB.App.UI.Components.EcamMenuSelector.Components;
using StarEFB.App.Utils;
using System;
using System.Linq;

namespace StarEFB.App.UI.Components.Menus.Settings;

internal partial class SettingsMenu : EcamMenu
{
  public override string MenuID => nameof(SettingsMenu);

  [Resolved]
  private StarBridgerManager StarBridgerManager { get; set; } = null!;

  protected override MenuSelectorButton SelectorButton { get; } = new()
  {
    Icon = FontAwesome.Solid.Cog,
  };

  private FillFlowContainer _content = null!;

  [BackgroundDependencyLoader]
  private void Load(MainConfigManager config)
  {
    ScrollableSection scroll = new() { RelativeSizeAxes = Axes.Both };
    _content = new FillFlowContainer
    {
      AutoSizeAxes = Axes.Y,
      Direction = FillDirection.Vertical,
      Spacing = new Vector2(0, 28),
      Padding = new MarginPadding(20),
      Width = 780,
    };
    scroll.Add(_content);
    AddInternal(scroll);

    _content.Add(CreateLabel(SettingsStrings.SettingsTitle, 40));

    FillFlowContainer telemetry = CreateSection(SettingsStrings.TelemetrySection);
    PairTextBox key = new()
    {
      Title = SettingsStrings.TelemetryKey,
      Placeholder = "some-key-phrase",
      RelativeSizeAxes = Axes.X,
      Width = 1,
    };
    key.TextBox.CommitOnFocusLost = true;
    key.TextBox.Text = config.GetApiKey();
    key.TextBox.OnCommit += (sender, _) => config.SetApiKey(sender.Text);
    telemetry.Add(key);
    telemetry.Add(CreateHint(SettingsStrings.TelemetryKeyTutorial));
    _content.Add(telemetry);

    FillFlowContainer appearance = CreateSection(SettingsStrings.AppearanceSection);
    GenericTheme generic = config.Get<GenericTheme>(MainSettings.SelectedGenericTheme);
    DropDown<GenericTheme> genericDropdown = new(Enum.GetValues<GenericTheme>().ToDictionary(SettingsStrings.ThemeName, x => x), generic)
    { 
      RelativeSizeAxes = Axes.X, 
      Height = 40 
    };

    genericDropdown.OnChange += () => config.SetValue(MainSettings.SelectedGenericTheme, genericDropdown.Selected);
    appearance.Add(CreateLabel(SettingsStrings.GenericSkin, 20));
    appearance.Add(genericDropdown);
    appearance.Add(CreateHint(SettingsStrings.GenericSkinTutorial));

    Theme configured = config.Get<Theme>(MainSettings.SelectedTheme);
    Theme manual = configured == Theme.Automatic ? Theme.GenericDark : configured;

    DropDown<Theme> skinDropdown = new(Enum.GetValues<Theme>().Where(x => x != Theme.Automatic).ToDictionary(SettingsStrings.ThemeName, x => x), manual)
    { 
      RelativeSizeAxes = Axes.X, 
      Height = 40 
    };

    SkinnableCheckbox overrideAutomatic = new()
    {
      LabelText = SettingsStrings.OverrideAutomaticSkin,
      RelativeSizeAxes = Axes.X,
      Height = 32,
    };

    overrideAutomatic.Current.Value = configured != Theme.Automatic;
    void UpdateOverride()
    {
      bool enabled = overrideAutomatic.Current.Value;
      skinDropdown.Enabled = enabled;
      config.SetValue(MainSettings.SelectedTheme, enabled ? skinDropdown.Selected : Theme.Automatic);
    }

    skinDropdown.OnChange += () =>
    {
      if (overrideAutomatic.Current.Value)
        config.SetValue(MainSettings.SelectedTheme, skinDropdown.Selected);
    };

    overrideAutomatic.Current.ValueChanged += _ => UpdateOverride();
    skinDropdown.Enabled = overrideAutomatic.Current.Value;
    appearance.Add(overrideAutomatic);
    appearance.Add(CreateLabel(SettingsStrings.Skin, 20));
    appearance.Add(skinDropdown);
    appearance.Add(CreateHint(SettingsStrings.AutomaticSkinTutorial));
    _content.Add(appearance);
  }

  protected override void Update()
  {
    base.Update();
    _content?.Width = Math.Min(780, DrawWidth);
  }

  private FillFlowContainer CreateSection(LocalisableString title)
  {
    FillFlowContainer section = new()
    {
      RelativeSizeAxes = Axes.X,
      AutoSizeAxes = Axes.Y,
      Direction = FillDirection.Vertical,
      Spacing = new Vector2(0, 10),
    };
    section.Add(CreateLabel(title, 24));
    return section;
  }

  private SpriteText CreateLabel(LocalisableString text, float size)
  {
    SpriteText label = new() { Text = text, Font = FontConstants.DefaultFont.With(size: size) };
    AddSkinningAction(t => label.Colour = t.GetPalette().Primary);
    return label;
  }

  private TextFlowContainer CreateHint(LocalisableString text)
  {
    TextFlowContainer hint = new(s => s.Font = FontConstants.DefaultFont.With(size: 16))
    {
      RelativeSizeAxes = Axes.X,
      AutoSizeAxes = Axes.Y,
      Text = text,
    };
    AddSkinningAction(t => hint.Colour = t.GetPalette().TextMuted);
    return hint;
  }

  public override double GetCurrentWeight()
  {
    if (!IsLoaded)
      return 0;
    return StarBridgerManager.ConnectionState != StarBridgerClientState.Connected ? double.MaxValue : 0;
  }
}
