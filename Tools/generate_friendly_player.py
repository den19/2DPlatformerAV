"""Generate friendly peach player sprite sheets matching existing grid sizes.

Player look: peach hero with a playful Adriano Celentano vibe
(dark wavy hair, long sideburns, thick brows, showman smile).
"""
from __future__ import annotations

import math
from pathlib import Path

from PIL import Image, ImageDraw

OUT = Path(r"c:\git\2DPlatformerAV\Assets\Character\Sprites")
CELL_W, CELL_H = 128, 126

# Warm peach / coral palette
BODY = (255, 176, 140, 255)
BODY_SHADOW = (232, 140, 110, 255)
BODY_LIGHT = (255, 210, 185, 255)
CHEEKS = (255, 130, 130, 180)
EYE = (35, 28, 32, 255)
EYE_SHINE = (255, 255, 255, 255)
SMILE = (180, 70, 80, 255)
HAND = (255, 190, 160, 255)
LEG = (240, 150, 120, 255)
SPARKLE = (255, 230, 120, 220)
HAIR = (28, 22, 26, 255)
HAIR_HI = (55, 42, 48, 255)
BROW = (22, 16, 20, 255)
JACKET = (45, 38, 48, 255)
JACKET_HI = (70, 60, 72, 255)


def blank_cell() -> Image.Image:
    return Image.new("RGBA", (CELL_W, CELL_H), (0, 0, 0, 0))


def ellipse(draw: ImageDraw.ImageDraw, cx, cy, rx, ry, fill):
    draw.ellipse([cx - rx, cy - ry, cx + rx, cy + ry], fill=fill)


def draw_celentano_hair(
    draw: ImageDraw.ImageDraw,
    hx: float,
    head_cy: float,
    scale: float,
    *,
    sideways: bool = False,
) -> None:
    """Voluminous dark hair + classic long sideburns."""
    if sideways:
        # Head lying to the left — hair piles above / behind
        ellipse(draw, hx - 4, head_cy - 10, 16 * scale, 10 * scale, HAIR)
        ellipse(draw, hx - 10, head_cy - 6, 12 * scale, 9 * scale, HAIR)
        ellipse(draw, hx + 2, head_cy - 12, 10 * scale, 7 * scale, HAIR)
        ellipse(draw, hx - 2, head_cy + 8, 5 * scale, 8 * scale, HAIR)  # sideburn
        return

    # Tall wavy bouffant
    ellipse(draw, hx, head_cy - 14 * scale, 25 * scale, 13 * scale, HAIR)
    ellipse(draw, hx - 11 * scale, head_cy - 16 * scale, 13 * scale, 10 * scale, HAIR)
    ellipse(draw, hx + 12 * scale, head_cy - 15 * scale, 12 * scale, 9 * scale, HAIR)
    ellipse(draw, hx - 2 * scale, head_cy - 21 * scale, 11 * scale, 9 * scale, HAIR)
    ellipse(draw, hx + 7 * scale, head_cy - 20 * scale, 9 * scale, 7 * scale, HAIR)
    ellipse(draw, hx - 7 * scale, head_cy - 18 * scale, 6 * scale, 3 * scale, HAIR_HI)

    # Sides wrapping the cheeks
    ellipse(draw, hx - 21 * scale, head_cy - 1 * scale, 7 * scale, 12 * scale, HAIR)
    ellipse(draw, hx + 21 * scale, head_cy - 1 * scale, 7 * scale, 12 * scale, HAIR)

    # Signature thick long sideburns (must read at 128px)
    for side in (-1, 1):
        sx = hx + side * 18 * scale
        ellipse(draw, sx, head_cy + 3 * scale, 5.5 * scale, 9 * scale, HAIR)
        ellipse(draw, sx + side * 0.8 * scale, head_cy + 11 * scale, 4.5 * scale, 8 * scale, HAIR)
        ellipse(draw, sx + side * 1.2 * scale, head_cy + 17 * scale, 3.5 * scale, 5 * scale, HAIR)


def draw_character(
    pose: str,
    t: float,
    *,
    hurt: bool = False,
    dead: bool = False,
    victory: bool = False,
    spawn_progress: float = 1.0,
) -> Image.Image:
    """Draw one character frame. t in [0,1) for looping motion."""
    img = blank_cell()
    draw = ImageDraw.Draw(img)

    # Base upright layout (friendlier than hunched original)
    cx = 64
    bob = math.sin(t * math.pi * 2) * 6.0
    sway = math.sin(t * math.pi * 2) * 3.5
    breath = 1.0 + math.sin(t * math.pi * 2) * 0.04

    if dead:
        # Flat on ground
        cy = 95
        ellipse(draw, cx, cy, 28, 16, BODY)
        ellipse(draw, cx - 10, cy - 2, 12, 12, JACKET)
        ellipse(draw, cx + 12, cy, 11, 11, JACKET)
        hx, hy = cx - 22, cy - 6
        ellipse(draw, hx, hy, 14, 14, BODY)  # head to the side
        draw_celentano_hair(draw, hx, hy, 0.85, sideways=True)
        # X eyes
        draw.line((hx - 6, hy - 4, hx + 2, hy + 4), fill=EYE, width=2)
        draw.line((hx + 2, hy - 4, hx - 6, hy + 4), fill=EYE, width=2)
        draw.line((hx + 4, hy - 4, hx + 12, hy + 4), fill=EYE, width=2)
        draw.line((hx + 12, hy - 4, hx + 4, hy + 4), fill=EYE, width=2)
        # limp limbs
        ellipse(draw, cx + 30, cy + 2, 8, 7, HAND)
        ellipse(draw, cx - 8, cy + 14, 7, 10, LEG)
        ellipse(draw, cx + 10, cy + 14, 7, 10, LEG)
        return img

    scale = max(0.15, spawn_progress)
    cy = 70 + bob

    if pose == "jump":
        cy -= 8 + abs(math.sin(t * math.pi)) * 6
    elif pose == "land":
        cy += 6 - t * 4
        bob = 0

    # Legs
    if pose == "run":
        phase = t * math.pi * 2
        l_off = math.sin(phase) * 14
        r_off = math.sin(phase + math.pi) * 14
        ellipse(draw, cx - 10 + sway, cy + 28 + l_off * 0.45, 8 * scale, 14 * scale, LEG)
        ellipse(draw, cx + 10 + sway, cy + 28 + r_off * 0.45, 8 * scale, 14 * scale, LEG)
        # feet
        ellipse(draw, cx - 10 + sway + l_off * 0.2, cy + 40 + l_off * 0.45, 9 * scale, 5 * scale, BODY_SHADOW)
        ellipse(draw, cx + 10 + sway + r_off * 0.2, cy + 40 + r_off * 0.45, 9 * scale, 5 * scale, BODY_SHADOW)
    elif pose == "jump":
        ellipse(draw, cx - 12 + sway, cy + 26, 8 * scale, 12 * scale, LEG)
        ellipse(draw, cx + 14 + sway, cy + 22, 8 * scale, 12 * scale, LEG)
        ellipse(draw, cx - 12 + sway, cy + 36, 9 * scale, 5 * scale, BODY_SHADOW)
        ellipse(draw, cx + 14 + sway, cy + 32, 9 * scale, 5 * scale, BODY_SHADOW)
    elif pose == "land":
        squat = 8
        ellipse(draw, cx - 14 + sway, cy + 30 - squat, 9 * scale, 10 * scale, LEG)
        ellipse(draw, cx + 14 + sway, cy + 30 - squat, 9 * scale, 10 * scale, LEG)
        ellipse(draw, cx - 14 + sway, cy + 38 - squat, 10 * scale, 5 * scale, BODY_SHADOW)
        ellipse(draw, cx + 14 + sway, cy + 38 - squat, 10 * scale, 5 * scale, BODY_SHADOW)
        cy += squat * 0.3
    else:
        # idle / spawn / hurt / victory legs
        lean = 4 if victory else 0
        ellipse(draw, cx - 10 + sway, cy + 28, 8 * scale, 13 * scale, LEG)
        ellipse(draw, cx + 10 + sway, cy + 28, 8 * scale, 13 * scale, LEG)
        ellipse(draw, cx - 10 + sway, cy + 40, 9 * scale, 5 * scale, BODY_SHADOW)
        ellipse(draw, cx + 10 + sway, cy + 40, 9 * scale, 5 * scale, BODY_SHADOW)
        if victory:
            cy -= lean

    # Torso + open dark jacket (Celentano stage look), peach belly still visible
    torso_cy = cy + 6
    tw = 22 * scale * breath
    th = 20 * scale * breath
    ellipse(draw, cx + sway, torso_cy, tw, th, BODY)
    # Jacket flaps on left/right of torso
    ellipse(draw, cx + sway - 14 * scale, torso_cy + 1, 10 * scale, 16 * scale, JACKET)
    ellipse(draw, cx + sway + 14 * scale, torso_cy + 1, 10 * scale, 16 * scale, JACKET)
    ellipse(draw, cx + sway - 12 * scale, torso_cy - 6 * scale, 8 * scale, 7 * scale, JACKET_HI)
    ellipse(draw, cx + sway + 12 * scale, torso_cy - 6 * scale, 8 * scale, 7 * scale, JACKET_HI)
    # Open chest / belly highlight
    ellipse(draw, cx + sway - 2, torso_cy - 2, 11 * scale * breath, 12 * scale * breath, BODY_LIGHT)

    # Arms / hands — victory gets a showman pose
    if pose == "run":
        phase = t * math.pi * 2
        ellipse(draw, cx - 26 + sway, cy + 4 + math.sin(phase + math.pi) * 8, 8 * scale, 8 * scale, HAND)
        ellipse(draw, cx + 26 + sway, cy + 4 + math.sin(phase) * 8, 8 * scale, 8 * scale, HAND)
    elif pose == "jump":
        ellipse(draw, cx - 28 + sway, cy - 4, 8 * scale, 8 * scale, HAND)
        ellipse(draw, cx + 28 + sway, cy - 2, 8 * scale, 8 * scale, HAND)
    elif victory:
        # One arm out, one raised — stage performer energy
        wave = math.sin(t * math.pi * 2) * 4
        ellipse(draw, cx - 28 + sway, cy + 2 + wave * 0.3, 9 * scale, 8 * scale, HAND)
        ellipse(draw, cx + 22 + sway, cy - 20 - wave, 9 * scale, 9 * scale, HAND)
    elif hurt:
        ellipse(draw, cx - 24 + sway, cy + 8, 8 * scale, 8 * scale, HAND)
        ellipse(draw, cx + 24 + sway, cy + 8, 8 * scale, 8 * scale, HAND)
    else:
        arm_bob = math.sin(t * math.pi * 2) * 2
        ellipse(draw, cx - 26 + sway, cy + 6 + arm_bob, 8 * scale, 8 * scale, HAND)
        ellipse(draw, cx + 26 + sway, cy + 6 - arm_bob, 8 * scale, 8 * scale, HAND)

    # Head
    head_cy = cy - 22
    if hurt:
        head_cy += 2
    hx = cx + sway
    ellipse(draw, hx, head_cy, 24 * scale, 22 * scale, BODY)
    ellipse(draw, hx - 5, head_cy - 5, 12 * scale, 10 * scale, BODY_LIGHT)

    # Celentano hair + sideburns (after head fill so hair sits on top)
    if scale > 0.2:
        draw_celentano_hair(draw, hx, head_cy, scale)

    # Thick expressive brows (chunky enough for sprite scale)
    if scale > 0.25 and not hurt:
        brow_y = head_cy - 6 * scale
        bw = max(2, int(2.6 * scale))
        draw.arc(
            [hx - 14 * scale, brow_y - 4 * scale, hx - 1 * scale, brow_y + 5 * scale],
            200,
            345,
            fill=BROW,
            width=bw,
        )
        draw.arc(
            [hx + 1 * scale, brow_y - 4 * scale, hx + 14 * scale, brow_y + 5 * scale],
            195,
            340,
            fill=BROW,
            width=bw,
        )

    # Face
    eye_y = head_cy - 1
    if hurt:
        draw.line(
            (hx - 12 * scale, eye_y, hx - 4 * scale, eye_y + 2),
            fill=EYE,
            width=max(2, int(3 * scale)),
        )
        draw.line(
            (hx + 4 * scale, eye_y + 2, hx + 12 * scale, eye_y),
            fill=EYE,
            width=max(2, int(3 * scale)),
        )
    else:
        er = max(2, int(3.6 * scale))
        ellipse(draw, hx - 8 * scale, eye_y, er, max(2, int(3.2 * scale)), EYE)
        ellipse(draw, hx + 8 * scale, eye_y, er, max(2, int(3.2 * scale)), EYE)
        ellipse(draw, hx - 7 * scale, eye_y - 1.5, max(1, int(1.4 * scale)), max(1, int(1.4 * scale)), EYE_SHINE)
        ellipse(draw, hx + 9 * scale, eye_y - 1.5, max(1, int(1.4 * scale)), max(1, int(1.4 * scale)), EYE_SHINE)

    # Cheeks
    if not hurt:
        ellipse(draw, hx - 14 * scale, head_cy + 6, 5 * scale, 3 * scale, CHEEKS)
        ellipse(draw, hx + 14 * scale, head_cy + 6, 5 * scale, 3 * scale, CHEEKS)

    # Wide charismatic smile
    smile_y = head_cy + 7
    if victory:
        draw.arc(
            [hx - 12 * scale, smile_y - 3, hx + 12 * scale, smile_y + 11],
            15,
            165,
            fill=SMILE,
            width=max(2, int(2.8 * scale)),
        )
    elif hurt:
        draw.arc(
            [hx - 8 * scale, smile_y + 2, hx + 8 * scale, smile_y + 12],
            200,
            340,
            fill=SMILE,
            width=max(2, int(2 * scale)),
        )
    else:
        draw.arc(
            [hx - 11 * scale, smile_y - 2, hx + 11 * scale, smile_y + 10],
            20,
            160,
            fill=SMILE,
            width=max(2, int(2.4 * scale)),
        )

    # Spawn sparkles / victory sparkles
    if spawn_progress < 1.0 or victory:
        for i, ang in enumerate((0.3, 1.2, 2.1, 3.5, 4.8)):
            sx = cx + math.cos(ang + t * 6) * (30 + i * 3)
            sy = head_cy + math.sin(ang + t * 6) * (22 + i * 2)
            r = 2 + (i % 2)
            ellipse(draw, sx, sy, r, r, SPARKLE)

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


def make_frames(count: int, pose: str, **kwargs) -> list[Image.Image]:
    frames = []
    for i in range(count):
        t = i / max(count, 1)
        frames.append(draw_character(pose, t, **kwargs))
    return frames


def main():
    sheets = {
        "PlayerIdle.png": (make_frames(42, "idle"), 7, 6),
        "PlayerRun.png": (make_frames(30, "run"), 6, 5),
        "PlayerJump.png": (make_frames(49, "jump"), 7, 7),
        "PlayerLand.png": (make_frames(6, "land"), 3, 2),
        "PlayerSpawn.png": (
            [
                draw_character("idle", i / 20, spawn_progress=(i + 1) / 20)
                for i in range(20)
            ],
            5,
            4,
        ),
        "PlayerHurt.png": (make_frames(12, "idle", hurt=True), 4, 3),
        "PlayerDeath.png": (make_frames(20, "idle", dead=True), 5, 4),
        "PlayerVictory.png": (make_frames(15, "idle", victory=True), 5, 3),
    }

    for name, (frames, cols, rows) in sheets.items():
        sheet = pack_sheet(frames, cols, rows)
        path = OUT / name
        sheet.save(path)
        print(f"Wrote {path.name} {sheet.size}")


if __name__ == "__main__":
    main()
