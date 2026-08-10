"""
Split Level1FullSource into 7 short, disability-friendly Italian-evening levels.
"""
from __future__ import annotations

import re
import uuid
from dataclasses import dataclass
from pathlib import Path

ROOT = Path(r"c:\git\2DPlatformerAV")
SCENES = ROOT / "Assets" / "Scenes"
SOURCE = SCENES / "Level1FullSource.unity"
BUILD_SETTINGS = ROOT / "ProjectSettings" / "EditorBuildSettings.asset"
MAIN_MENU_GUID = "6d3527ec2e2e6244da0d10e96cb602a3"
LEVEL1_GUID = "2cda990e2423bbf4892e6590ba056729"
ENEMY_GUID = "f158aa2be3df6489185ef721f6fd79c1"
ENEMIES_XF = "292457042"
TOKENS_XF = "1889797501"
ZONES_XF = "311588741"
START_PORTAL_XF = "421228357"
END_PORTAL_XF = "480004327"


@dataclass
class Palette:
    camera: str
    ambient: str
    far: str
    mid: str
    level: str
    foreground: str


@dataclass
class LevelDef:
    name: str
    title: str
    x0: float
    x1: float
    start: tuple[float, float]
    end: tuple[float, float]
    max_enemies: int
    max_tokens: int
    palette: Palette
    guid: str


LEVELS = [
    LevelDef(
        "Level1", "Tuscany Courtyard", -2.0, 20.0, (0.39, -0.49), (18.2, -0.35),
        0, 8,
        Palette(
            "{r: 0.97, g: 0.84, b: 0.62, a: 1}", "{r: 0.90, g: 0.78, b: 0.58, a: 1}",
            "{r: 0.94, g: 0.74, b: 0.50, a: 1}", "{r: 0.58, g: 0.74, b: 0.78, a: 1}",
            "{r: 1, g: 0.97, b: 0.92, a: 1}", "{r: 1, g: 0.93, b: 0.86, a: 1}",
        ),
        LEVEL1_GUID,
    ),
    LevelDef(
        "Level2", "Olive Steps", 18.0, 40.0, (19.0, -0.35), (37.5, -1.70),
        1, 10,
        Palette(
            "{r: 0.90, g: 0.86, b: 0.62, a: 1}", "{r: 0.78, g: 0.80, b: 0.55, a: 1}",
            "{r: 0.82, g: 0.72, b: 0.45, a: 1}", "{r: 0.52, g: 0.70, b: 0.68, a: 1}",
            "{r: 0.96, g: 0.97, b: 0.88, a: 1}", "{r: 0.94, g: 0.92, b: 0.78, a: 1}",
        ),
        "a1b2c3d4e5f64789a0b1c2d3e4f50617",
    ),
    LevelDef(
        "Level3", "Terracotta Lane", 38.0, 60.0, (39.0, -1.70), (57.5, -2.80),
        1, 10,
        Palette(
            "{r: 0.96, g: 0.72, b: 0.55, a: 1}", "{r: 0.88, g: 0.62, b: 0.48, a: 1}",
            "{r: 0.90, g: 0.55, b: 0.40, a: 1}", "{r: 0.55, g: 0.68, b: 0.74, a: 1}",
            "{r: 1, g: 0.94, b: 0.88, a: 1}", "{r: 1, g: 0.88, b: 0.78, a: 1}",
        ),
        "b2c3d4e5f6074891a1b2c3d4e5f61728",
    ),
    LevelDef(
        "Level4", "Amalfi Lookout", 58.0, 80.0, (59.0, -2.50), (77.5, -6.40),
        1, 10,
        Palette(
            "{r: 0.78, g: 0.86, b: 0.92, a: 1}", "{r: 0.70, g: 0.78, b: 0.85, a: 1}",
            "{r: 0.85, g: 0.68, b: 0.55, a: 1}", "{r: 0.42, g: 0.70, b: 0.82, a: 1}",
            "{r: 0.96, g: 0.97, b: 0.95, a: 1}", "{r: 0.95, g: 0.92, b: 0.88, a: 1}",
        ),
        "c3d4e5f6071849a2b2c3d4e5f6283940",
    ),
    LevelDef(
        "Level5", "Lemon Promenade", 78.0, 102.0, (79.0, -6.00), (99.5, -5.20),
        1, 12,
        Palette(
            "{r: 0.98, g: 0.90, b: 0.55, a: 1}", "{r: 0.92, g: 0.84, b: 0.48, a: 1}",
            "{r: 0.95, g: 0.78, b: 0.40, a: 1}", "{r: 0.50, g: 0.74, b: 0.72, a: 1}",
            "{r: 1, g: 0.98, b: 0.90, a: 1}", "{r: 1, g: 0.95, b: 0.78, a: 1}",
        ),
        "d4e5f60718294ab3c3d4e5f639405a51",
    ),
    LevelDef(
        "Level6", "Cypress Rise", 100.0, 126.0, (101.5, -4.50), (123.5, -1.40),
        1, 10,
        Palette(
            "{r: 0.82, g: 0.78, b: 0.62, a: 1}", "{r: 0.70, g: 0.72, b: 0.55, a: 1}",
            "{r: 0.72, g: 0.62, b: 0.48, a: 1}", "{r: 0.45, g: 0.62, b: 0.68, a: 1}",
            "{r: 0.94, g: 0.95, b: 0.88, a: 1}", "{r: 0.90, g: 0.90, b: 0.80, a: 1}",
        ),
        "e5f60718293a4bc4d4e5f64a516b6272",
    ),
    LevelDef(
        "Level7", "Sunset Gate", 124.0, 150.0, (125.5, -1.40), (146.61, -8.26),
        0, 8,
        Palette(
            "{r: 0.95, g: 0.62, b: 0.48, a: 1}", "{r: 0.85, g: 0.52, b: 0.40, a: 1}",
            "{r: 0.88, g: 0.48, b: 0.35, a: 1}", "{r: 0.48, g: 0.58, b: 0.72, a: 1}",
            "{r: 1, g: 0.94, b: 0.88, a: 1}", "{r: 1, g: 0.86, b: 0.76, a: 1}",
        ),
        "f60718293a4b5cd5e5f65b627c738384",
    ),
]


def split_docs(text: str) -> list[str]:
    parts = re.split(r"(?m)^--- ", text)
    docs: list[str] = []
    if parts[0].strip():
        docs.append(parts[0])
    for p in parts[1:]:
        docs.append("--- " + p)
    return docs


def doc_id(doc: str) -> str | None:
    m = re.match(r"--- !u!\d+ &(\d+)", doc)
    return m.group(1) if m else None


def parse_enemies(text: str) -> list[dict]:
    docs = split_docs(text)
    stripped_by_inst: dict[str, str] = {}
    enemies: list[dict] = []

    for d in docs:
        if d.startswith("--- !u!4 &") and " stripped\n" in d[:80] and ENEMY_GUID in d:
            sid = doc_id(d)
            pm = re.search(r"m_PrefabInstance: \{fileID: (\d+)\}", d)
            if sid and pm:
                stripped_by_inst[pm.group(1)] = sid

    for d in docs:
        if not d.startswith("--- !u!1001 &"):
            continue
        if f"guid: {ENEMY_GUID}, type: 3}}" not in d:
            continue
        if f"m_SourcePrefab: {{fileID: 100100000, guid: {ENEMY_GUID}, type: 3}}" not in d:
            continue
        inst = doc_id(d)
        xm = re.search(r"propertyPath: m_LocalPosition\.x\n\s+value: ([-\d.]+)", d)
        ym = re.search(r"propertyPath: m_LocalPosition\.y\n\s+value: ([-\d.]+)", d)
        if not inst or not xm or not ym:
            continue
        enemies.append(
            {
                "inst": inst,
                "stripped": stripped_by_inst.get(inst),
                "x": float(xm.group(1)),
                "y": float(ym.group(1)),
            }
        )
    return enemies


def parse_named_objects(docs: list[str], name: str) -> list[dict]:
    id_to_doc = {doc_id(d): d for d in docs if doc_id(d)}
    found = []
    for d in docs:
        if not d.startswith("--- !u!1 &"):
            continue
        if not re.search(rf"(?m)^  m_Name: {re.escape(name)}$", d):
            continue
        go_id = doc_id(d)
        comps = re.findall(r"component: \{fileID: (\d+)\}", d)
        pos = None
        for cid in comps:
            td = id_to_doc.get(cid)
            if td and td.startswith("--- !u!4 &"):
                pm = re.search(
                    r"m_LocalPosition: \{x: ([-\d.]+), y: ([-\d.]+), z: ([-\d.]+)\}",
                    td,
                )
                if pm:
                    pos = (float(pm.group(1)), float(pm.group(2)), float(pm.group(3)))
                break
        if pos is None:
            continue
        found.append({"go": go_id, "comps": comps, "x": pos[0], "y": pos[1], "z": pos[2]})
    return found


def set_children_list(docs: list[str], transform_id: str, child_ids: list[str]) -> None:
    for i, d in enumerate(docs):
        if not d.startswith(f"--- !u!4 &{transform_id}\n"):
            continue
        if child_ids:
            children_block = "  m_Children:\n" + "".join(
                f"  - {{fileID: {cid}}}\n" for cid in child_ids
            )
        else:
            children_block = "  m_Children: []\n"
        docs[i] = re.sub(
            r"  m_Children:\n(?:  - \{fileID: \d+\}\n)*|  m_Children: \[\]\n",
            children_block,
            d,
            count=1,
        )
        return
    raise RuntimeError(f"transform {transform_id} not found")


def replace_transform_xy(docs: list[str], transform_id: str, x: float, y: float) -> None:
    for i, d in enumerate(docs):
        if not d.startswith(f"--- !u!4 &{transform_id}\n"):
            continue
        docs[i] = re.sub(
            r"m_LocalPosition: \{x: [-\d.]+, y: [-\d.]+, z: ([-\d.]+)\}",
            lambda m: f"m_LocalPosition: {{x: {x:.5f}, y: {y:.5f}, z: {m.group(1)}}}",
            d,
            count=1,
        )
        return
    raise RuntimeError(f"missing transform {transform_id}")


def deactivate_go(docs: list[str], go_id: str) -> None:
    for i, d in enumerate(docs):
        if d.startswith(f"--- !u!1 &{go_id}\n"):
            docs[i] = re.sub(r"(?m)^  m_IsActive: 1$", "  m_IsActive: 0", d, count=1)
            return


def apply_palette(text: str, p: Palette) -> str:
    reps = [
        ("  m_BackGroundColor: {r: 0.95, g: 0.78, b: 0.58, a: 1}", f"  m_BackGroundColor: {p.camera}"),
        ("  m_AmbientSkyColor: {r: 0.85, g: 0.72, b: 0.55, a: 1}", f"  m_AmbientSkyColor: {p.ambient}"),
        ("  m_Color: {r: 0.92, g: 0.70, b: 0.52, a: 1}", f"  m_Color: {p.far}"),
        ("  m_Color: {r: 0.55, g: 0.72, b: 0.78, a: 1}", f"  m_Color: {p.mid}"),
        ("  m_Color: {r: 1, g: 0.96, b: 0.90, a: 1}", f"  m_Color: {p.level}"),
        ("  m_Color: {r: 1, g: 0.90, b: 0.82, a: 1}", f"  m_Color: {p.foreground}"),
    ]
    for old, new in reps:
        text = text.replace(old, new)
    return text


def soften_gameplay(text: str) -> str:
    text = text.replace("    jumpModifier: 1.25", "    jumpModifier: 1.45")
    text = text.replace("  m_Size: {x: 1.6, y: 2.6}", "  m_Size: {x: 2.8, y: 3.4}", 1)
    return text


def slow_enemy_body(body: str) -> str:
    if "propertyPath: maxSpeed" in body:
        return re.sub(
            r"(propertyPath: maxSpeed\n\s+value: )[-\d.]+",
            r"\g<1>2.5",
            body,
            count=1,
        )
    inject = (
        "    - target: {fileID: 2651140156555518892, guid: "
        f"{ENEMY_GUID},\n"
        "        type: 3}\n"
        "      propertyPath: maxSpeed\n"
        "      value: 2.5\n"
        "      objectReference: {fileID: 0}\n"
    )
    return body.replace("    m_RemovedComponents:", inject + "    m_RemovedComponents:")


def make_soft_wall(go_id: int, xf_id: int, col_id: int, name: str, x: float, y: float) -> str:
    return f"""--- !u!1 &{go_id}
GameObject:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {{fileID: 0}}
  m_PrefabInstance: {{fileID: 0}}
  m_PrefabAsset: {{fileID: 0}}
  serializedVersion: 6
  m_Component:
  - component: {{fileID: {xf_id}}}
  - component: {{fileID: {col_id}}}
  m_Layer: 0
  m_Name: {name}
  m_TagString: Untagged
  m_Icon: {{fileID: 0}}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &{xf_id}
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {{fileID: 0}}
  m_PrefabInstance: {{fileID: 0}}
  m_PrefabAsset: {{fileID: 0}}
  m_GameObject: {{fileID: {go_id}}}
  serializedVersion: 2
  m_LocalRotation: {{x: 0, y: 0, z: 0, w: 1}}
  m_LocalPosition: {{x: {x:.5f}, y: {y:.5f}, z: 0}}
  m_LocalScale: {{x: 1, y: 1, z: 1}}
  m_ConstrainProportionsScale: 0
  m_Children: []
  m_Father: {{fileID: {ZONES_XF}}}
  m_LocalEulerAnglesHint: {{x: 0, y: 0, z: 0}}
--- !u!61 &{col_id}
BoxCollider2D:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {{fileID: 0}}
  m_PrefabInstance: {{fileID: 0}}
  m_PrefabAsset: {{fileID: 0}}
  m_GameObject: {{fileID: {go_id}}}
  m_Enabled: 1
  serializedVersion: 3
  m_Density: 1
  m_Material: {{fileID: 0}}
  m_IncludeLayers:
    serializedVersion: 2
    m_Bits: 0
  m_ExcludeLayers:
    serializedVersion: 2
    m_Bits: 0
  m_LayerOverridePriority: 0
  m_ForceSendLayers:
    serializedVersion: 2
    m_Bits: 4294967295
  m_ForceReceiveLayers:
    serializedVersion: 2
    m_Bits: 4294967295
  m_ContactCaptureLayers:
    serializedVersion: 2
    m_Bits: 4294967295
  m_CallbackLayers:
    serializedVersion: 2
    m_Bits: 4294967295
  m_IsTrigger: 0
  m_UsedByEffector: 0
  m_CompositeOperation: 0
  m_CompositeOrder: 0
  m_Offset: {{x: 0, y: 0}}
  m_SpriteTilingProperty:
    border: {{x: 0, y: 0, z: 0, w: 0}}
    pivot: {{x: 0, y: 0}}
    oldSize: {{x: 0, y: 0}}
    newSize: {{x: 0, y: 0}}
    adaptiveTilingThreshold: 0
    drawMode: 0
    adaptiveTiling: 0
  m_AutoTiling: 0
  m_Size: {{x: 1.2, y: 24}}
  m_EdgeRadius: 0
"""


def make_fall_zone(go_id: int, xf_id: int, col_id: int, script_id: int, x: float, y: float, width: float) -> str:
    return f"""--- !u!1 &{go_id}
GameObject:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {{fileID: 0}}
  m_PrefabInstance: {{fileID: 0}}
  m_PrefabAsset: {{fileID: 0}}
  serializedVersion: 6
  m_Component:
  - component: {{fileID: {xf_id}}}
  - component: {{fileID: {col_id}}}
  - component: {{fileID: {script_id}}}
  m_Layer: 0
  m_Name: EasyFallZone
  m_TagString: Untagged
  m_Icon: {{fileID: 0}}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &{xf_id}
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {{fileID: 0}}
  m_PrefabInstance: {{fileID: 0}}
  m_PrefabAsset: {{fileID: 0}}
  m_GameObject: {{fileID: {go_id}}}
  serializedVersion: 2
  m_LocalRotation: {{x: 0, y: 0, z: 0, w: 1}}
  m_LocalPosition: {{x: {x:.5f}, y: {y:.5f}, z: 0}}
  m_LocalScale: {{x: 1, y: 1, z: 1}}
  m_ConstrainProportionsScale: 0
  m_Children: []
  m_Father: {{fileID: {ZONES_XF}}}
  m_LocalEulerAnglesHint: {{x: 0, y: 0, z: 0}}
--- !u!61 &{col_id}
BoxCollider2D:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {{fileID: 0}}
  m_PrefabInstance: {{fileID: 0}}
  m_PrefabAsset: {{fileID: 0}}
  m_GameObject: {{fileID: {go_id}}}
  m_Enabled: 1
  serializedVersion: 3
  m_Density: 1
  m_Material: {{fileID: 0}}
  m_IncludeLayers:
    serializedVersion: 2
    m_Bits: 0
  m_ExcludeLayers:
    serializedVersion: 2
    m_Bits: 0
  m_LayerOverridePriority: 0
  m_ForceSendLayers:
    serializedVersion: 2
    m_Bits: 4294967295
  m_ForceReceiveLayers:
    serializedVersion: 2
    m_Bits: 4294967295
  m_ContactCaptureLayers:
    serializedVersion: 2
    m_Bits: 4294967295
  m_CallbackLayers:
    serializedVersion: 2
    m_Bits: 4294967295
  m_IsTrigger: 1
  m_UsedByEffector: 0
  m_CompositeOperation: 0
  m_CompositeOrder: 0
  m_Offset: {{x: 0, y: 0}}
  m_SpriteTilingProperty:
    border: {{x: 0, y: 0, z: 0, w: 0}}
    pivot: {{x: 0, y: 0}}
    oldSize: {{x: 0, y: 0}}
    newSize: {{x: 0, y: 0}}
    adaptiveTilingThreshold: 0
    drawMode: 0
    adaptiveTiling: 0
  m_AutoTiling: 0
  m_Size: {{x: {width:.2f}, y: 8}}
  m_EdgeRadius: 0
--- !u!114 &{script_id}
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {{fileID: 0}}
  m_PrefabInstance: {{fileID: 0}}
  m_PrefabAsset: {{fileID: 0}}
  m_GameObject: {{fileID: {go_id}}}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {{fileID: 11500000, guid: f9473387ae50744bf946308793bd64e9, type: 3}}
  m_Name: 
  m_EditorClassIdentifier: 
"""


def read_meta_guid(path: Path) -> str | None:
    if not path.exists():
        return None
    m = re.search(r"(?m)^guid: ([a-f0-9]{32})$", path.read_text(encoding="utf-8"))
    return m.group(1) if m else None


def write_meta(path: Path, guid: str) -> None:
    # Preserve Unity-assigned GUID if the .meta already exists.
    existing = read_meta_guid(path)
    if existing:
        guid = existing
    path.write_text(
        f"""fileFormatVersion: 2
guid: {guid}
DefaultImporter:
  externalObjects: {{}}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
""",
        encoding="utf-8",
    )


def build_level(source_text: str, level: LevelDef) -> str:
    docs = split_docs(source_text)
    enemies = parse_enemies(source_text)

    in_range = [
        e for e in enemies
        if level.x0 <= e["x"] <= level.x1 and (abs(e["x"]) + abs(e["y"]) > 0.05)
    ]
    in_range.sort(key=lambda e: abs(e["x"] - (level.x0 + level.x1) * 0.5))
    keep_enemies = in_range[: level.max_enemies]
    keep_inst = {e["inst"] for e in keep_enemies}
    enemy_child_ids = [e["stripped"] for e in keep_enemies if e.get("stripped")]

    remove_ids: set[str] = set()
    for e in enemies:
        if e["inst"] in keep_inst:
            continue
        remove_ids.add(e["inst"])
        if e.get("stripped"):
            remove_ids.add(e["stripped"])

    tokens = parse_named_objects(docs, "Token")
    in_tok = [t for t in tokens if level.x0 <= t["x"] <= level.x1]
    in_tok.sort(key=lambda t: t["x"])
    if len(in_tok) > level.max_tokens:
        step = len(in_tok) / float(level.max_tokens)
        in_tok = [in_tok[int(i * step)] for i in range(level.max_tokens)]
    keep_token_go = {t["go"] for t in in_tok}
    token_child_ids = []
    for t in tokens:
        if t["go"] in keep_token_go:
            token_child_ids.append(t["comps"][0])
            continue
        remove_ids.add(t["go"])
        remove_ids.update(t["comps"])
    tok_by_xf = {t["comps"][0]: t["x"] for t in in_tok}
    token_child_ids = sorted(token_child_ids, key=lambda cid: tok_by_xf.get(cid, 0))

    for dz in parse_named_objects(docs, "DeathZone"):
        deactivate_go(docs, dz["go"])
    for alien in parse_named_objects(docs, "Alien"):
        deactivate_go(docs, alien["go"])

    # Rebuild docs: drop removed, slow kept enemies
    new_docs = []
    for d in docs:
        did = doc_id(d)
        if did and did in remove_ids:
            continue
        if d.startswith("--- !u!1001 &") and ENEMY_GUID in d and "m_SourcePrefab:" in d:
            mid = doc_id(d)
            if mid not in keep_inst:
                continue
            # slow this enemy
            d = re.sub(
                rf"(--- !u!1001 &{mid}\nPrefabInstance:\n)([\s\S]*?)(m_SourcePrefab: \{{fileID: 100100000, guid: {ENEMY_GUID}, type: 3\}})",
                lambda m: m.group(1) + slow_enemy_body(m.group(2)) + m.group(3),
                d,
                count=1,
            )
        new_docs.append(d)
    docs = new_docs

    set_children_list(docs, ENEMIES_XF, enemy_child_ids)
    set_children_list(docs, TOKENS_XF, token_child_ids)
    replace_transform_xy(docs, START_PORTAL_XF, level.start[0], level.start[1])
    replace_transform_xy(docs, END_PORTAL_XF, level.end[0], level.end[1])

    base = 930000000 + (int(level.name[-1]) * 1000)
    left_go, left_xf, left_col = base + 1, base + 2, base + 3
    right_go, right_xf, right_col = base + 4, base + 5, base + 6
    fall_go, fall_xf, fall_col, fall_script = base + 7, base + 8, base + 9, base + 10
    mid_y = (level.start[1] + level.end[1]) * 0.5
    wall_docs = (
        make_soft_wall(left_go, left_xf, left_col, "SoftWallLeft", level.start[0] - 2.2, mid_y + 4.0)
        + make_soft_wall(right_go, right_xf, right_col, "SoftWallRight", level.end[0] + 2.0, mid_y + 4.0)
        + make_fall_zone(
            fall_go, fall_xf, fall_col, fall_script,
            (level.start[0] + level.end[0]) * 0.5,
            min(level.start[1], level.end[1]) - 10.0,
            max(24.0, (level.end[0] - level.start[0]) + 12.0),
        )
    )
    insert_at = len(docs)
    for i, d in enumerate(docs):
        if d.startswith("--- !u!1660057539"):
            insert_at = i
            break
    docs[insert_at:insert_at] = [p for p in split_docs(wall_docs) if p.startswith("--- ")]

    zones_children = []
    for d in docs:
        if d.startswith(f"--- !u!4 &{ZONES_XF}\n"):
            zones_children = re.findall(r"- \{fileID: (\d+)\}", d)
            break
    for xf in (str(left_xf), str(right_xf), str(fall_xf)):
        if xf not in zones_children:
            zones_children.append(xf)
    set_children_list(docs, ZONES_XF, zones_children)

    text = "".join(docs)
    if not text.endswith("\n"):
        text += "\n"
    text = apply_palette(text, level.palette)
    text = soften_gameplay(text)
    return text


def update_build_settings(level_guids: list[tuple[str, str]]) -> None:
    menu_guid = read_meta_guid(SCENES / "MainMenu.unity.meta") or MAIN_MENU_GUID
    lines = [
        "%YAML 1.1",
        "%TAG !u! tag:unity3d.com,2011:",
        "--- !u!1045 &1",
        "EditorBuildSettings:",
        "  m_ObjectHideFlags: 0",
        "  serializedVersion: 2",
        "  m_Scenes:",
        "  - enabled: 1",
        "    path: Assets/Scenes/MainMenu.unity",
        f"    guid: {menu_guid}",
    ]
    for path, guid in level_guids:
        meta = Path(str(ROOT / path) + ".meta")
        real = read_meta_guid(meta) or guid
        lines += ["  - enabled: 1", f"    path: {path}", f"    guid: {real}"]
    lines += [
        "  m_configObjects:",
        "    com.unity.input.settings.actions: {fileID: -944628639613478452, guid: 5e716bb9195b9eb49a2ccb4c51691dc6,",
        "      type: 3}",
        "",
    ]
    BUILD_SETTINGS.write_text("\n".join(lines), encoding="utf-8")


def main() -> None:
    assert SOURCE.exists(), f"missing {SOURCE}"
    source_text = SOURCE.read_text(encoding="utf-8")
    assert "SoftWallLeft" not in source_text, "source backup looks already split"
    assert source_text.count("m_Name: Token\n") >= 80

    level_guids: list[tuple[str, str]] = []
    for level in LEVELS:
        out_path = SCENES / f"{level.name}.unity"
        print(f"Building {level.name} ({level.title}) ...")
        text = build_level(source_text, level)
        out_path.write_text(text, encoding="utf-8")
        guid = LEVEL1_GUID if level.name == "Level1" else level.guid
        write_meta(out_path.with_suffix(".unity.meta"), guid)
        level_guids.append((f"Assets/Scenes/{level.name}.unity", guid))

        enemies = parse_enemies(text)
        tokens = len(re.findall(r"(?m)^  m_Name: Token$", text))
        kids = re.search(
            rf"--- !u!4 &{ENEMIES_XF}\nTransform:\n[\s\S]*?m_Children:(.*?)\n  m_Father",
            text,
            re.S,
        )
        kid_ids = re.findall(r"fileID: (\d+)", kids.group(1)) if kids else []
        print(
            f"  tokens={tokens} enemies={len(enemies)} kids={kid_ids} "
            f"start={level.start} end={level.end}"
        )
        for e in enemies:
            assert e.get("stripped") and e["stripped"] in kid_ids, (
                level.name,
                e["inst"],
                e.get("stripped"),
                kid_ids,
            )

    update_build_settings(level_guids)
    print("Updated EditorBuildSettings.asset")
    print("Done.")


if __name__ == "__main__":
    main()
