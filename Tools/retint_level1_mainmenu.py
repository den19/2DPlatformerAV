from pathlib import Path

level = Path(r"c:\git\2DPlatformerAV\Assets\Scenes\Level1.unity")
text = level.read_text(encoding="utf-8")

replacements = [
    (
        "  m_BackGroundColor: {r: 0.8021093, g: 0.86806047, b: 0.9716981, a: 0}",
        "  m_BackGroundColor: {r: 0.04, g: 0.06, b: 0.14, a: 1}",
    ),
    (
        "  m_Color: {r: 0.8370417, g: 0.8397469, b: 0.8490566, a: 1}",
        "  m_Color: {r: 0.28, g: 0.24, b: 0.48, a: 1}",
    ),
    (
        "  m_Color: {r: 0.6765753, g: 0.75813824, b: 0.7924528, a: 1}",
        "  m_Color: {r: 0.32, g: 0.58, b: 0.72, a: 1}",
    ),
    (
        "  m_Color: {r: 1, g: 0.85, b: 0.7, a: 1}",
        "  m_Color: {r: 0.98, g: 0.45, b: 0.32, a: 1}",
    ),
    (
        "  m_Color: {r: 1, g: 0.75, b: 0.45, a: 0.85}",
        "  m_Color: {r: 0.98, g: 0.45, b: 0.32, a: 0.85}",
    ),
    (
        "  m_Color: {r: 0.75, g: 0.95, b: 1, a: 1}",
        "  m_Color: {r: 0.33, g: 0.80, b: 0.95, a: 1}",
    ),
    (
        "  m_Color: {r: 0.55, g: 0.9, b: 1, a: 0.9}",
        "  m_Color: {r: 0.33, g: 0.80, b: 0.95, a: 0.9}",
    ),
]

old_level = """  m_AnimationFrameRate: 1
  m_Color: {r: 1, g: 1, b: 1, a: 1}
  m_Origin: {x: -21, y: -38, z: 0}"""
new_level = """  m_AnimationFrameRate: 1
  m_Color: {r: 0.78, g: 0.88, b: 1, a: 1}
  m_Origin: {x: -21, y: -38, z: 0}"""
assert old_level in text, "Level tilemap color block not found"
text = text.replace(old_level, new_level, 1)

old_fg = """  m_AnimationFrameRate: 1
  m_Color: {r: 1, g: 1, b: 1, a: 1}
  m_Origin: {x: -15, y: -31, z: 0}"""
new_fg = """  m_AnimationFrameRate: 1
  m_Color: {r: 0.92, g: 0.78, b: 0.86, a: 1}
  m_Origin: {x: -15, y: -31, z: 0}"""
assert old_fg in text, "Foreground tilemap color block not found"
text = text.replace(old_fg, new_fg, 1)

for old, new in replacements:
    count = text.count(old)
    assert count >= 1, f"missing: {old}"
    text = text.replace(old, new)
    print(f"replaced {count}x")

old_amb = "  m_AmbientSkyColor: {r: 0.212, g: 0.227, b: 0.259, a: 1}"
new_amb = "  m_AmbientSkyColor: {r: 0.12, g: 0.16, b: 0.28, a: 1}"
if old_amb in text:
    text = text.replace(old_amb, new_amb, 1)
    print("ambient sky updated")

level.write_text(text, encoding="utf-8")
print("Level1.unity updated")

for path, reps in [
    (
        Path(r"c:\git\2DPlatformerAV\Assets\Prefabs\StartPortal.prefab"),
        [
            (
                "  m_Color: {r: 1, g: 0.85, b: 0.7, a: 1}",
                "  m_Color: {r: 0.98, g: 0.45, b: 0.32, a: 1}",
            ),
            (
                "  m_Color: {r: 1, g: 0.75, b: 0.45, a: 0.85}",
                "  m_Color: {r: 0.98, g: 0.45, b: 0.32, a: 0.85}",
            ),
        ],
    ),
    (
        Path(r"c:\git\2DPlatformerAV\Assets\Prefabs\EndPortal.prefab"),
        [
            (
                "  m_Color: {r: 0.75, g: 0.95, b: 1, a: 1}",
                "  m_Color: {r: 0.33, g: 0.80, b: 0.95, a: 1}",
            ),
            (
                "  m_Color: {r: 0.55, g: 0.9, b: 1, a: 0.9}",
                "  m_Color: {r: 0.33, g: 0.80, b: 0.95, a: 0.9}",
            ),
        ],
    ),
]:
    t = path.read_text(encoding="utf-8")
    for old, new in reps:
        assert old in t, f"{path.name} missing {old}"
        t = t.replace(old, new)
    path.write_text(t, encoding="utf-8")
    print(f"{path.name} updated")

pp = Path(r"c:\git\2DPlatformerAV\Assets\Rendering\PostProcessVolume.asset")
ppt = pp.read_text(encoding="utf-8")
ppt2 = ppt.replace(
    "  tint:\n    m_OverrideState: 1\n    m_Value: {r: 1, g: 1, b: 1, a: 1}",
    "  tint:\n    m_OverrideState: 1\n    m_Value: {r: 0.55, g: 0.85, b: 1, a: 1}",
)
ppt2 = ppt2.replace(
    "  color:\n    m_OverrideState: 1\n    m_Value: {r: 0, g: 0, b: 0, a: 1}",
    "  color:\n    m_OverrideState: 1\n    m_Value: {r: 0.15, g: 0.05, b: 0.28, a: 1}",
)
ppt2 = ppt2.replace(
    "  intensity:\n    m_OverrideState: 1\n    m_Value: 0.1\n  smoothness:",
    "  intensity:\n    m_OverrideState: 1\n    m_Value: 0.22\n  smoothness:",
)
assert ppt2 != ppt, "PostProcessVolume unchanged"
pp.write_text(ppt2, encoding="utf-8")
print("PostProcessVolume updated")
