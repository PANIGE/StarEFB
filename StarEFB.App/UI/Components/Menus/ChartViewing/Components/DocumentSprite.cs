using osu.Framework.Bindables;
using osu.Framework.Graphics.Rendering;
using osu.Framework.Graphics.Shaders;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using StarEFB.Navigation.Models;
using System.IO;

namespace StarEFB.App.UI.Components.Menus.ChartViewing.Components;

[LongRunningLoad]
public partial class DocumentSprite : Sprite
{
  public BindableBool Inverted { get; } = new BindableBool();

  private IShader _defaultShader = null!;
  private IShader _invertShader = null!;

  private IShader ActiveShader => Inverted.Value ? _invertShader : _defaultShader;

  public new Texture? Texture
  {
    get => base.Texture;
    set
    {
      if (base.Texture == value)
        return;

      base.Texture = value;

      if (value != null && value.DisplayHeight > 0)
      {
        FillAspectRatio = value.DisplayWidth / value.DisplayHeight;
        Alpha = 1f;
      }
      else
      {
        FillAspectRatio = 1f;
        Alpha = 0f;
      }
    }
  }

  public DocumentPage Document { get; }

  public DocumentSprite(DocumentPage document)
  {
    RelativeSizeAxes = Axes.Both;
    FillMode = FillMode.Fit;
    Anchor = Anchor.Centre;
    Origin = Anchor.Centre;
    Document = document;
  }

  [BackgroundDependencyLoader]
  private void Load(ShaderManager shaders, LargeTextureStore largeTextures)
  {
    _defaultShader = shaders.Load(VertexShaderDescriptor.TEXTURE_2, FragmentShaderDescriptor.TEXTURE);
    _invertShader = shaders.Load(VertexShaderDescriptor.TEXTURE_2, "LuminanceInvert");
    Texture = largeTextures.Get("Textures/Charts/" + Document.ResourcePath);
  }

  protected override void LoadComplete()
  {
    base.LoadComplete();

    Inverted.BindValueChanged(e =>
    {
      TextureShader = e.NewValue
          ? _invertShader
          : _defaultShader;

      Invalidate(Invalidation.DrawNode);
    }, true);
  }
}
