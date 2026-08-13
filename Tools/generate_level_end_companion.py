"""Generate the level-end companion spritesheet (Ornella Muti–inspired blonde pixie).

Same chibi ellipse language as Tools/generate_friendly_player.py so she reads as
the matching Italian-cinema partner waiting at each EndPortal.
"""
from __future__ import annotations

import math
from pathlib import Path

from PIL import Image, ImageDraw

OUT = Path(r"c:\git\2DPlatformerAV\Assets\Resources\Characters")
CELL_W, CELL_H = 128, 126
IDLE_FRAMES = 8
WAVE_FRAMES = 8
COLS = 8
ROWS = 2

BODY = (255, 186, 155, 255)
BODY_SHADOW = (232, 148, 118, 255)
BODY_LIGHT = (255, 218, 192, 255)
CHEEKS = (255, 128, 138, 190)
EYE = (42, 30, 34, 255)
EYE_SHINE = (255, 255, 255, 255)
LASH = (32, 22, 26, 255)
SMILE = (186, 72, 86, 255)
HAND = (255, 196, 168, 255)
LEG = (244, 158, 128, 255)

HAIR = (236, 196, 92, 255)
HAIR_HI = (255, 232, 150, 255)
HAIR_SHADOW = (204, 154, 62, 255)
BROW = (168, 118, 58, 255)

DRESS = (196, 72, 78, 255)
DRESS_SHADOW = (158, 48, 56, 255)
DRESS_HI = (224, 108, 108, 255)
COLLAR = (255, 236, 214, 255)
GOLD = (236, 188, 72, 255)
GOLD_HI = (255, 230, 140, 255)


def blank_cell() -> Image.Image:
    return Image.new("RGBA", (CELL_W, CELL_H), (0, 0, 0, 0))


def ellipse(draw: ImageDraw.ImageDraw, cx, cy, rx, ry, fill):
    draw.ellipse([cx - rx, cy - ry, cx + rx, cy + ry], fill=fill)


def draw_muti_hair(draw: ImageDraw.ImageDraw, hx: float, head_cy: float, scale: float) -> None:
    """Short blonde pixie: cropped sides, tousled crown, wispy bangs."""
    s = scale
    # Crown volume
    ellipse(draw, hx, head_cy - 15 * s, 21 * s, 12 * s, HAIR)
    ellipse(draw, hx - 8 * s, head_cy - 19 * s, 10 * s, 7 * s, HAIR)
    ellipse(draw, hx + 7 * s, head_cy - 18 * s, 9 * s, 7 * s, HAIR)
    ellipse(draw, hx + 1 * s, head_cy - 22 * s, 8 * s, 6 * s, HAIR)
    ellipse(draw, hx - 12 * s, head_cy - 16 * s, 7 * s, 6 * s, HAIR)

    # Short sides — cropped pixie, no long sideburns
    ellipse(draw, hx - 20 * s, head_cy - 4 * s, 6 * s, 8 * s, HAIR)
    ellipse(draw, hx + 20 * s, head_cy - 4 * s, 6 * s, 8 * s, HAIR)
    ellipse(draw, hx - 19 * s, head_cy + 2 * s, 4.5 * s, 5 * s, HAIR_SHADOW)
    ellipse(draw, hx + 19 * s, head_cy + 2 * s, 4.5 * s, 5 * s, HAIR_SHADOW)

    # Wispy bangs sitting on the forehead, not over the eyes
    ellipse(draw, hx - 6 * s, head_cy - 13 * s, 10 * s, 4.5 * s, HAIR)
    ellipse(draw, hx + 7 * s, head_cy - 12 * s, 8 * s, 4 * s, HAIR)
    ellipse(draw, hx + 1 * s, head_cy - 15 * s, 6 * s, 3.2 * s, HAIR_HI)

    # Highlights
    ellipse(draw, hx - 5 * s, head_cy - 18 * s, 6 * s, 3 * s, HAIR_HI)
    ellipse(draw, hx + 6 * s, head_cy - 16 * s, 4 * s, 2.4 * s, HAIR_HI)


def draw_companion(t: float, *, wave: bool = False) -> Image.Image:
    img = blank_cell()
    draw = ImageDraw.Draw(img)

    cx = 64
    bob = math.sin(t * math.pi * 2) * 5.0
    sway = math.sin(t * math.pi * 2) * 2.8
    breath = 1.0 + math.sin(t * math.pi * 2) * 0.035
    cy = 72 + bob
    scale = 1.0

    wave_lift = 0.0
    if wave:
        wave_lift = 10 + math.sin(t * math.pi * 2) * 5

    # Legs under a short skirt
    ellipse(draw, cx - 9 + sway, cy + 30, 7 * scale, 12 * scale, LEG)
    ellipse(draw, cx + 9 + sway, cy + 30, 7 * scale, 12 * scale, LEG)
    ellipse(draw, cx - 9 + sway, cy + 41, 8 * scale, 4.5 * scale, BODY_SHADOW)
    ellipse(draw, cx + 9 + sway, cy + 41, 8 * scale, 4.5 * scale, BODY_SHADOW)

    # Skirt + bodice (warm Italian red)
    torso_cy = cy + 8
    ellipse(draw, cx + sway, torso_cy + 10, 20 * scale * breath, 14 * scale, DRESS)
    ellipse(draw, cx + sway, torso_cy + 14, 18 * scale, 8 * scale, DRESS_SHADOW)
    ellipse(draw, cx + sway, torso_cy, 15 * scale * breath, 13 * scale, DRESS)
    ellipse(draw, cx + sway - 6, torso_cy - 2, 7 * scale, 6 * scale, DRESS_HI)
    # Cream collar
    ellipse(draw, cx + sway, torso_cy - 9, 10 * scale, 5 * scale, COLLAR)
    ellipse(draw, cx + sway, torso_cy - 6, 6 * scale, 3 * scale, BODY)

    # Arms
    if wave:
        ellipse(draw, cx - 24 + sway, cy + 7, 7.5 * scale, 7.5 * scale, HAND)
        ellipse(draw, cx + 18 + sway, cy - 16 - wave_lift * 0.15, 8 * scale, 8 * scale, HAND)
        # raised forearm hint
        ellipse(draw, cx + 20 + sway, cy - 6 - wave_lift * 0.08, 5 * scale, 8 * scale, BODY)
    else:
        arm_bob = math.sin(t * math.pi * 2) * 2.2
        ellipse(draw, cx - 24 + sway, cy + 8 + arm_bob, 7.5 * scale, 7.5 * scale, HAND)
        ellipse(draw, cx + 24 + sway, cy + 8 - arm_bob, 7.5 * scale, 7.5 * scale, HAND)

    # Head
    head_cy = cy - 20
    hx = cx + sway
    ellipse(draw, hx, head_cy, 22 * scale, 21 * scale, BODY)
    ellipse(draw, hx - 5, head_cy - 5, 11 * scale, 9 * scale, BODY_LIGHT)

    draw_muti_hair(draw, hx, head_cy, scale)

    # Gold hoops
    ellipse(draw, hx - 21 * scale, head_cy + 7 * scale, 2.4 * scale, 3.2 * scale, GOLD)
    ellipse(draw, hx + 21 * scale, head_cy + 7 * scale, 2.4 * scale, 3.2 * scale, GOLD)
    ellipse(draw, hx - 21 * scale, head_cy + 6 * scale, 1.1 * scale, 1.1 * scale, GOLD_HI)
    ellipse(draw, hx + 21 * scale, head_cy + 6 * scale, 1.1 * scale, 1.1 * scale, GOLD_HI)

    # Slim arched brows
    brow_y = head_cy - 6 * scale
    bw = 2
    draw.arc(
        [hx - 13 * scale, brow_y - 3 * scale, hx - 1 * scale, brow_y + 4 * scale],
        210,
        340,
        fill=BROW,
        width=bw,
    )
    draw.arc(
        [hx + 1 * scale, brow_y - 3 * scale, hx + 13 * scale, brow_y + 4 * scale],
        200,
        330,
        fill=BROW,
        width=bw,
    )

    # Almond eyes + lashes
    eye_y = head_cy - 1
    er = 3
    ellipse(draw, hx - 8 * scale, eye_y, er, 3, EYE)
    ellipse(draw, hx + 8 * scale, eye_y, er, 3, EYE)
    ellipse(draw, hx - 7 * scale, eye_y - 1.4, 1.3, 1.3, EYE_SHINE)
    ellipse(draw, hx + 9 * scale, eye_y - 1.4, 1.3, 1.3, EYE_SHINE)
    draw.line(
        (hx - 12 * scale, eye_y - 3, hx - 5 * scale, eye_y - 5),
        fill=LASH,
        width=1,
    )
    draw.line(
        (hx + 5 * scale, eye_y - 5, hx + 12 * scale, eye_y - 3),
        fill=LASH,
        width=1,
    )

    ellipse(draw, hx - 13 * scale, head_cy + 6, 4.5 * scale, 2.8 * scale, CHEEKS)
    ellipse(draw, hx + 13 * scale, head_cy + 6, 4.5 * scale, 2.8 * scale, CHEEKS)

    smile_y = head_cy + 7
    draw.arc(
        [hx - 10 * scale, smile_y - 2, hx + 10 * scale, smile_y + 9],
        20,
        160,
        fill=SMILE,
        width=2,
    )

    return img


def pack_sheet(frames: list[Image.Image], cols: int, rows: int) -> Image.Image:
    sheet = Image.new("RGBA", (cols * CELL_W, rows * CELL_H), (0, 0, 0, 0))
    for i, frame in enumerate(frames):
        if i >= cols * rows:
            break
        x = (i % cols) * CELL_W
        y = (i // cols) * CELL_H
        sheet.paste(frame, (x, y), frame)
    return sheet


def make_heart(size: int = 64) -> Image.Image:
    img = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    draw = ImageDraw.Draw(img)
    cx, cy = size * 0.5, size * 0.42
    s = size / 64.0
    fill = (236, 86, 110, 255)
    hi = (255, 160, 170, 255)
    ellipse(draw, cx - 10 * s, cy, 13 * s, 13 * s, fill)
    ellipse(draw, cx + 10 * s, cy, 13 * s, 13 * s, fill)
    draw.polygon(
        [
            (cx - 22 * s, cy + 4 * s),
            (cx + 22 * s, cy + 4 * s),
            (cx, cy + 28 * s),
        ],
        fill=fill,
    )
    ellipse(draw, cx - 12 * s, cy - 4 * s, 5 * s, 4 * s, hi)
    return img


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    frames = []
    for i in range(IDLE_FRAMES):
        frames.append(draw_companion(i / IDLE_FRAMES, wave=False))
    for i in range(WAVE_FRAMES):
        frames.append(draw_companion(i / WAVE_FRAMES, wave=True))

    sheet = pack_sheet(frames, COLS, ROWS)
    companion_path = OUT / "LevelEndCompanion.png"
    sheet.save(companion_path)
    print(f"Wrote {companion_path} {sheet.size}")

    heart_path = OUT / "MeetingHeart.png"
    make_heart(64).save(heart_path)
    print(f"Wrote {heart_path}")


if __name__ == "__main__":
    main()
