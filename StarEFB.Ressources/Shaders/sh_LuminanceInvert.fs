#ifndef LUMINANCE_INVERT_FS
#define LUMINANCE_INVERT_FS

#include "sh_Utils.h"
#include "sh_Masking.h"
#include "sh_TextureWrapping.h"

layout(location = 2) in mediump vec2 v_TexCoord;
layout(set = 0, binding = 0) uniform lowp texture2D m_Texture;
layout(set = 0, binding = 1) uniform lowp sampler m_Sampler;
layout(location = 0) out vec4 o_Colour;

// Invert HSL lightness while preserving hue and saturation.
vec3 invertLightness(vec3 rgb)
{
    float hi = max(max(rgb.r, rgb.g), rgb.b);
    float lo = min(min(rgb.r, rgb.g), rgb.b);
    return clamp(rgb + vec3(1.0 - hi - lo), 0.0, 1.0);
}

void main(void)
{
    vec2 coord = wrap(v_TexCoord, v_TexRect);
    vec4 colour = wrappedSampler(coord, v_TexRect, m_Texture, m_Sampler, -0.9);
    colour.rgb = invertLightness(colour.rgb);
    o_Colour = getRoundedColor(colour, coord);
}

#endif
