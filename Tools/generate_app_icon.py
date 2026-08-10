"""Generate a friendly Android app icon matching the peach player art style."""
from __future__ import annotations

import math
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter

OUT = Path(r"c:\git\2DPlatformerAV\Assets\Art\AppIcon")
SIZE = 1024

BODY = (255, 176, 140, 255)
BODY_SHADOW = (232, 140, 110, 255)
BODY_LIGHT = (255, 210, 185, 255)
CHEEKS = (255, 130, 130, 200)
EYE = (35, 28, 32, 255)
EYE_SHINE = (255, 255, 255, 255)
SMILE = (180, 70, 80, 255)
HAND = (255, 190, 160, 255)
LEG = (240, 150, 120, 255)
SPARKLE = (255, 230, 120, 230)
# Adriano Celentano–inspired hair / brows
HAIR = (28, 22, 26, 255)
HAIR_HI = (55, 42, 48, 255)
BROW = (22, 16, 20, 255)
JACKET = (45, 38, 48, 255)
JACKET_HI = (70, 60, 72, 255)


def ellipse(draw: ImageDraw.ImageDraw, cx, cy, rx, ry, fill):
    draw.ellipse([cx - rx, cy - ry, cx + rx, cy + ry], fill=fill)


def lerp(a, b, t):
    return int(a + (b - a) * t)


def make_background() -> Image.Image:
    """Warm Italian-evening sky — playful nod without going full portrait."""
    img = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    px = img.load()
    top = (90, 150, 220)
    mid = (255, 170, 120)
    bottom = (255, 210, 150)
    for y in range(SIZE):
        t = y / (SIZE - 1)
        if t < 0.45:
            u = t / 0.45
            r = lerp(top[0], mid[0], u)
            g = lerp(top[1], mid[1], u)
            b = lerp(top[2], mid[2], u)
        else:
            u = (t - 0.45) / 0.55
            r = lerp(mid[0], bottom[0], u)
            g = lerp(mid[1], bottom[1], u)
            b = lerp(mid[2], bottom[2], u)
        for x in range(SIZE):
            dx = (x - SIZE * 0.5) / (SIZE * 0.5)
            dy = (y - SIZE * 0.45) / (SIZE * 0.5)
            lift = max(0.0, 1.0 - (dx * dx + dy * dy) * 0.35)
            px[x, y] = (
                min(255, int(r + 14 * lift)),
                min(255, int(g + 10 * lift)),
                min(255, int(b + 6 * lift)),
                255,
            )

    draw = ImageDraw.Draw(img)
    ellipse(draw, SIZE * 0.5, SIZE * 0.78, SIZE * 0.38, SIZE * 0.12, (100, 170, 110, 90))
    # Soft clouds
    for cx, cy, s in ((220, 200, 1.0), (780, 240, 0.8), (520, 150, 0.55)):
        ellipse(draw, cx, cy, 70 * s, 36 * s, (255, 240, 230, 200))
        ellipse(draw, cx - 40 * s, cy + 6 * s, 48 * s, 28 * s, (255, 235, 220, 170))
        ellipse(draw, cx + 42 * s, cy + 4 * s, 50 * s, 30 * s, (255, 235, 220, 170))
    # Little sun disc (Celentano energy / stage spotlight vibe)
    ellipse(draw, 820, 180, 55, 55, (255, 220, 120, 180))
    ellipse(draw, 820, 180, 38, 38, (255, 240, 170, 200))
    return img


def draw_celentano_hair(draw: ImageDraw.ImageDraw, cx: float, head_cy: float, scale: float) -> None:
    """Voluminous dark hair + classic long sideburns — a light Celentano nod."""
    # Tall wavy bouffant (not a flat bowl cut)
    ellipse(draw, cx, head_cy - 14 * scale, 25 * scale, 14 * scale, HAIR)
    ellipse(draw, cx - 12 * scale, head_cy - 18 * scale, 14 * scale, 11 * scale, HAIR)
    ellipse(draw, cx + 14 * scale, head_cy - 17 * scale, 13 * scale, 10 * scale, HAIR)
    ellipse(draw, cx - 2 * scale, head_cy - 24 * scale, 12 * scale, 10 * scale, HAIR)
    ellipse(draw, cx + 8 * scale, head_cy - 23 * scale, 10 * scale, 8 * scale, HAIR)
    # Soft highlight wave
    ellipse(draw, cx - 8 * scale, head_cy - 21 * scale, 7 * scale, 3.5 * scale, HAIR_HI)
    ellipse(draw, cx + 4 * scale, head_cy - 19 * scale, 5 * scale, 2.5 * scale, HAIR_HI)

    # Hair sides wrapping the cheeks
    ellipse(draw, cx - 23 * scale, head_cy - 2 * scale, 7 * scale, 13 * scale, HAIR)
    ellipse(draw, cx + 23 * scale, head_cy - 2 * scale, 7 * scale, 13 * scale, HAIR)

    # Signature long pointed sideburns (the Celentano tell)
    for side in (-1, 1):
        sx = cx + side * 21 * scale
        # Upper burn connected to hair
        ellipse(draw, sx, head_cy + 4 * scale, 5 * scale, 9 * scale, HAIR)
        # Longer taper down the cheek
        ellipse(draw, sx + side * 0.5 * scale, head_cy + 12 * scale, 4 * scale, 8 * scale, HAIR)
        ellipse(draw, sx + side * 0.8 * scale, head_cy + 18 * scale, 3 * scale, 5 * scale, HAIR)


def make_foreground() -> Image.Image:
    """Peach hero with a playful Adriano Celentano look (hair, sideburns, cool smile)."""
    img = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    draw = ImageDraw.Draw(img)

    cx = SIZE * 0.5
    cy = SIZE * 0.54
    scale = 5.6

    # Soft shadow
    ellipse(draw, cx, cy + 38 * scale, 22 * scale, 8 * scale, (80, 60, 50, 45))

    # Cool stage pose — one arm out, one up (showman energy)
    ellipse(draw, cx - 10 * scale, cy + 28 * scale, 8 * scale, 13 * scale, LEG)
    ellipse(draw, cx + 12 * scale, cy + 28 * scale, 8 * scale, 13 * scale, LEG)
    ellipse(draw, cx - 10 * scale, cy + 40 * scale, 9 * scale, 5 * scale, BODY_SHADOW)
    ellipse(draw, cx + 12 * scale, cy + 40 * scale, 9 * scale, 5 * scale, BODY_SHADOW)

    torso_cy = cy + 6 * scale
    ellipse(draw, cx, torso_cy, 22 * scale, 20 * scale, BODY)
    ellipse(draw, cx - 14 * scale, torso_cy + 1 * scale, 10 * scale, 16 * scale, JACKET)
    ellipse(draw, cx + 14 * scale, torso_cy + 1 * scale, 10 * scale, 16 * scale, JACKET)
    ellipse(draw, cx - 12 * scale, torso_cy - 6 * scale, 8 * scale, 7 * scale, JACKET_HI)
    ellipse(draw, cx + 12 * scale, torso_cy - 6 * scale, 8 * scale, 7 * scale, JACKET_HI)
    ellipse(draw, cx - 2 * scale, torso_cy - 2 * scale, 11 * scale, 12 * scale, BODY_LIGHT)

    # Arms: left out to the side, right raised (charismatic performer)
    ellipse(draw, cx - 30 * scale, cy + 2 * scale, 9 * scale, 8 * scale, HAND)
    ellipse(draw, cx + 24 * scale, cy - 16 * scale, 9 * scale, 9 * scale, HAND)

    # Head
    head_cy = cy - 22 * scale
    ellipse(draw, cx, head_cy, 24 * scale, 22 * scale, BODY)
    ellipse(draw, cx - 5 * scale, head_cy - 5 * scale, 12 * scale, 10 * scale, BODY_LIGHT)

    # Hair + sideburns on top of head
    draw_celentano_hair(draw, cx, head_cy, scale)

    # Thick expressive brows
    brow_y = head_cy - 8 * scale
    draw.arc(
        [cx - 16 * scale, brow_y - 4 * scale, cx - 2 * scale, brow_y + 6 * scale],
        200,
        340,
        fill=BROW,
        width=max(3, int(2.4 * scale)),
    )
    draw.arc(
        [cx + 2 * scale, brow_y - 4 * scale, cx + 16 * scale, brow_y + 6 * scale],
        200,
        340,
        fill=BROW,
        width=max(3, int(2.4 * scale)),
    )

    # Eyes — a bit narrower / cooler
    eye_y = head_cy - 1 * scale
    ellipse(draw, cx - 8 * scale, eye_y, 4.2 * scale, 3.6 * scale, EYE)
    ellipse(draw, cx + 8 * scale, eye_y, 4.2 * scale, 3.6 * scale, EYE)
    ellipse(draw, cx - 7 * scale, eye_y - 1.2 * scale, 1.4 * scale, 1.4 * scale, EYE_SHINE)
    ellipse(draw, cx + 9 * scale, eye_y - 1.2 * scale, 1.4 * scale, 1.4 * scale, EYE_SHINE)

    # Cheeks
    ellipse(draw, cx - 14 * scale, head_cy + 6 * scale, 5 * scale, 3 * scale, CHEEKS)
    ellipse(draw, cx + 14 * scale, head_cy + 6 * scale, 5 * scale, 3 * scale, CHEEKS)

    # Wide charismatic Celentano-ish smile
    smile_y = head_cy + 7 * scale
    draw.arc(
        [
            cx - 12 * scale,
            smile_y - 3 * scale,
            cx + 12 * scale,
            smile_y + 12 * scale,
        ],
        15,
        165,
        fill=SMILE,
        width=max(3, int(3.0 * scale)),
    )

    # Tiny sparkles (keep friendly game vibe)
    for i, ang in enumerate((0.3, 1.3, 2.2, 4.0, 5.2)):
        sx = cx + math.cos(ang) * (36 + i * 2) * scale
        sy = head_cy + math.sin(ang) * (24 + i) * scale
        r = (2.2 + (i % 2)) * scale * 0.5
        ellipse(draw, sx, sy, r, r, SPARKLE)
        if i % 2 == 0:
            w = max(2, int(scale * 0.65))
            draw.line((sx - r * 1.5, sy, sx + r * 1.5, sy), fill=SPARKLE, width=w)
            draw.line((sx, sy - r * 1.5, sx, sy + r * 1.5), fill=SPARKLE, width=w)

    return img


def make_full(background: Image.Image, foreground: Image.Image) -> Image.Image:
    # Rounded mask for legacy/round launcher icons
    full = background.copy()
    full.alpha_composite(foreground)

    mask = Image.new("L", (SIZE, SIZE), 0)
    mask_draw = ImageDraw.Draw(mask)
    corner = int(SIZE * 0.22)
    mask_draw.rounded_rectangle([0, 0, SIZE - 1, SIZE - 1], radius=corner, fill=255)
    # Slight soften so edges aren't harsh at small sizes
    mask = mask.filter(ImageFilter.GaussianBlur(radius=1.2))

    out = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    out.paste(full, (0, 0), mask)
    return out


def write_meta(path: Path, guid: str, *, alpha: bool) -> None:
    meta = f"""fileFormatVersion: 2
guid: {guid}
TextureImporter:
  internalIDToNameTable: []
  externalObjects: {{}}
  serializedVersion: 13
  mipmaps:
    mipMapMode: 0
    enableMipMap: 0
    sRGBTexture: 1
    linearTexture: 0
    fadeOut: 0
    borderMipMap: 0
    mipMapsPreserveCoverage: 0
    alphaTestReferenceValue: 0.5
    mipMapFadeDistanceStart: 1
    mipMapFadeDistanceEnd: 3
  bumpmap:
    convertToNormalMap: 0
    externalNormalMap: 0
    heightScale: 0.25
    normalMapFilter: 0
    flipGreenChannel: 0
  isReadable: 0
  streamingMipmaps: 0
  streamingMipmapsPriority: 0
  vTOnly: 0
  ignoreMipmapLimit: 0
  grayScaleToAlpha: 0
  generateCubemap: 6
  cubemapConvolution: 0
  seamlessCubemap: 0
  textureFormat: 1
  maxTextureSize: 2048
  textureSettings:
    serializedVersion: 2
    filterMode: 1
    aniso: 1
    mipBias: 0
    wrapU: 1
    wrapV: 1
    wrapW: 1
  nPOTScale: 0
  lightmap: 0
  compressionQuality: 50
  spriteMode: 0
  spriteExtrude: 1
  spriteMeshType: 1
  alignment: 0
  spritePivot: {{x: 0.5, y: 0.5}}
  spritePixelsToUnits: 100
  spriteBorder: {{x: 0, y: 0, z: 0, w: 0}}
  spriteGenerateFallbackPhysicsShape: 1
  alphaUsage: 1
  alphaIsTransparency: {1 if alpha else 0}
  spriteTessellationDetail: -1
  textureType: 0
  textureShape: 1
  singleChannelComponent: 0
  flipbookRows: 1
  flipbookColumns: 1
  maxTextureSizeSet: 0
  compressionQualitySet: 0
  textureFormatSet: 0
  ignorePngGamma: 0
  applyGammaDecoding: 0
  swizzle: 50462976
  cookieLightType: 0
  platformSettings:
  - serializedVersion: 4
    buildTarget: DefaultTexturePlatform
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 1
    compressionQuality: 50
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 0
    ignorePlatformSupport: 0
    androidETC2FallbackOverride: 0
    forceMaximumCompressionQuality_BC6H_BC7: 0
  - serializedVersion: 4
    buildTarget: Android
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 0
    compressionQuality: 100
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 1
    ignorePlatformSupport: 0
    androidETC2FallbackOverride: 0
    forceMaximumCompressionQuality_BC6H_BC7: 0
  spriteSheet:
    serializedVersion: 2
    sprites: []
    outline: []
    physicsShape: []
    bones: []
    spriteID: 
    internalID: 0
    vertices: []
    indices: 
    edges: []
    weights: []
    secondaryTextures: []
    nameFileIdTable: {{}}
  mipmapLimitGroupName: 
  pSDRemoveMatte: 0
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"""
    path.write_text(meta, encoding="utf-8")


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    background = make_background()
    foreground = make_foreground()
    full = make_full(background, foreground)

    bg_path = OUT / "AppIconBackground.png"
    fg_path = OUT / "AppIconForeground.png"
    full_path = OUT / "AppIcon.png"

    background.save(bg_path)
    foreground.save(fg_path)
    full.save(full_path)

    write_meta(OUT / "AppIconBackground.png.meta", "a1b2c3d4e5f64789a0b1c2d3e4f50617", alpha=False)
    write_meta(OUT / "AppIconForeground.png.meta", "b2c3d4e5f6a74890b1c2d3e4f5061728", alpha=True)
    write_meta(OUT / "AppIcon.png.meta", "c3d4e5f6a7b84901c2d3e4f506172839", alpha=True)

    print(f"Wrote {bg_path}")
    print(f"Wrote {fg_path}")
    print(f"Wrote {full_path}")


if __name__ == "__main__":
    main()
