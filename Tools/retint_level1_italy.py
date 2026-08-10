"""Restore Level1 to warm Italian-evening style; replace Archway with Ionic pillars."""
from __future__ import annotations

from pathlib import Path

ROOT = Path(r"c:\git\2DPlatformerAV")
LEVEL = ROOT / "Assets" / "Scenes" / "Level1.unity"
START_PREFAB = ROOT / "Assets" / "Prefabs" / "StartPortal.prefab"
END_PREFAB = ROOT / "Assets" / "Prefabs" / "EndPortal.prefab"
POST = ROOT / "Assets" / "Rendering" / "PostProcessVolume.asset"

PILLAR_GUID = "d32081989b63bfc458b2c74587383f52"
PALM_GUID = "5bdb2f4b3ff9ecc4bbc9878bb3f10708"
ARCHWAY_GUID = "12a73f1b3e53f3840b64c010d57df085"
CRYSTAL_GUID = "4818f33f1596dba42819f243b7be0e43"


def replace_once(text: str, old: str, new: str, label: str) -> str:
    assert old in text, f"missing: {label}"
    return text.replace(old, new, 1)


def replace_all(text: str, old: str, new: str, label: str, min_count: int = 1) -> str:
    count = text.count(old)
    assert count >= min_count, f"missing: {label} (found {count})"
    return text.replace(old, new)


def make_pillar_go(
    go_id: int,
    xf_id: int,
    sr_id: int,
    name: str,
    father_id: int,
    x: float,
    y: float,
    scale: float,
    color: str,
    sorting: int = 1,
) -> str:
    return f"""--- !u!1 &{go_id}
GameObject:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {{fileID: 0}}
  m_PrefabInstance: {{fileID: 0}}
  m_PrefabAsset: {{fileID: 0}}
  serializedVersion: 6
  m_Component:
  - component: {{fileID: {xf_id}}}
  - component: {{fileID: {sr_id}}}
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
  m_LocalPosition: {{x: {x}, y: {y}, z: 0.1}}
  m_LocalScale: {{x: {scale}, y: {scale}, z: 1}}
  m_ConstrainProportionsScale: 0
  m_Children: []
  m_Father: {{fileID: {father_id}}}
  m_LocalEulerAnglesHint: {{x: 0, y: 0, z: 0}}
--- !u!212 &{sr_id}
SpriteRenderer:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {{fileID: 0}}
  m_PrefabInstance: {{fileID: 0}}
  m_PrefabAsset: {{fileID: 0}}
  m_GameObject: {{fileID: {go_id}}}
  m_Enabled: 1
  m_CastShadows: 0
  m_ReceiveShadows: 0
  m_DynamicOccludee: 1
  m_StaticShadowCaster: 0
  m_MotionVectors: 1
  m_LightProbeUsage: 0
  m_ReflectionProbeUsage: 0
  m_RayTracingMode: 0
  m_RayTraceProcedural: 0
  m_RenderingLayerMask: 1
  m_RendererPriority: 0
  m_Materials:
  - {{fileID: 2100000, guid: 9dfc825aed78fcd4ba02077103263b40, type: 2}}
  m_StaticBatchInfo:
    firstSubMesh: 0
    subMeshCount: 0
  m_StaticBatchRoot: {{fileID: 0}}
  m_ProbeAnchor: {{fileID: 0}}
  m_LightProbeVolumeOverride: {{fileID: 0}}
  m_ScaleInLightmap: 1
  m_ReceiveGI: 1
  m_PreserveUVs: 0
  m_IgnoreNormalsForChartDetection: 0
  m_ImportantGI: 0
  m_StitchLightmapSeams: 0
  m_SelectedEditorRenderState: 0
  m_MinimumChartSize: 4
  m_AutoUVMaxDistance: 0.5
  m_AutoUVMaxAngle: 89
  m_LightmapParameters: {{fileID: 0}}
  m_SortingLayerID: 0
  m_SortingLayer: 0
  m_SortingOrder: {sorting}
  m_Sprite: {{fileID: 21300000, guid: {PILLAR_GUID}, type: 3}}
  m_Color: {color}
  m_FlipX: 0
  m_FlipY: 0
  m_DrawMode: 0
  m_Size: {{x: 2.2, y: 6.12}}
  m_AdaptiveModeThreshold: 0.5
  m_SpriteTileMode: 0
  m_WasSpriteAssigned: 1
  m_MaskInteraction: 0
  m_SpriteSortPoint: 0
"""


def patch_level_clean(text: str) -> str:
    # Camera / parallax / ambient
    text = replace_all(
        text,
        "  m_BackGroundColor: {r: 0.04, g: 0.06, b: 0.14, a: 1}",
        "  m_BackGroundColor: {r: 0.95, g: 0.78, b: 0.58, a: 1}",
        "camera bg",
    )
    text = replace_all(
        text,
        "  m_AmbientSkyColor: {r: 0.12, g: 0.16, b: 0.28, a: 1}",
        "  m_AmbientSkyColor: {r: 0.85, g: 0.72, b: 0.55, a: 1}",
        "ambient sky",
    )
    text = replace_all(
        text,
        "  m_Color: {r: 0.28, g: 0.24, b: 0.48, a: 1}",
        "  m_Color: {r: 0.92, g: 0.70, b: 0.52, a: 1}",
        "far background",
    )
    text = replace_all(
        text,
        "  m_Color: {r: 0.32, g: 0.58, b: 0.72, a: 1}",
        "  m_Color: {r: 0.55, g: 0.72, b: 0.78, a: 1}",
        "mid background",
    )
    text = replace_once(
        text,
        """  m_AnimationFrameRate: 1
  m_Color: {r: 0.78, g: 0.88, b: 1, a: 1}
  m_Origin: {x: -21, y: -38, z: 0}""",
        """  m_AnimationFrameRate: 1
  m_Color: {r: 1, g: 0.96, b: 0.90, a: 1}
  m_Origin: {x: -21, y: -38, z: 0}""",
        "level tilemap",
    )
    text = replace_once(
        text,
        """  m_AnimationFrameRate: 1
  m_Color: {r: 0.92, g: 0.78, b: 0.86, a: 1}
  m_Origin: {x: -15, y: -31, z: 0}""",
        """  m_AnimationFrameRate: 1
  m_Color: {r: 1, g: 0.90, b: 0.82, a: 1}
  m_Origin: {x: -15, y: -31, z: 0}""",
        "foreground tilemap",
    )

    start_sand = "{r: 1, g: 0.90, b: 0.72, a: 1}"
    end_marble = "{r: 1, g: 0.94, b: 0.82, a: 1}"

    # --- StartPortal children + convert Archway block into PillarLeft, insert PillarRight ---
    text = replace_once(
        text,
        """  m_Children:
  - {fileID: 9100000012}
  - {fileID: 9100000022}
  - {fileID: 9100000032}
  m_Father: {fileID: 0}""",
        """  m_Children:
  - {fileID: 9100000012}
  - {fileID: 9100000042}
  - {fileID: 9100000022}
  - {fileID: 9100000032}
  m_Father: {fileID: 0}""",
        "start portal children",
    )

    # Rewrite Start Archway object in place as PillarLeft
    text = replace_once(
        text,
        """  m_Name: Archway
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &9100000012
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 9100000011}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 1.1, z: 0.1}
  m_LocalScale: {x: 0.55, y: 0.55, z: 1}""",
        """  m_Name: PillarLeft
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &9100000012
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 9100000011}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: -0.85, y: 1.15, z: 0.1}
  m_LocalScale: {x: 0.38, y: 0.38, z: 1}""",
        "start pillar left xf",
    )
    text = replace_once(
        text,
        f"""  m_SortingOrder: 1
  m_Sprite: {{fileID: 21300000, guid: {ARCHWAY_GUID}, type: 3}}
  m_Color: {{r: 0.98, g: 0.45, b: 0.32, a: 1}}
  m_FlipX: 0
  m_FlipY: 0
  m_DrawMode: 0
  m_Size: {{x: 4.48, y: 4.27}}""",
        f"""  m_SortingOrder: 1
  m_Sprite: {{fileID: 21300000, guid: {PILLAR_GUID}, type: 3}}
  m_Color: {start_sand}
  m_FlipX: 0
  m_FlipY: 0
  m_DrawMode: 0
  m_Size: {{x: 2.2, y: 6.12}}""",
        "start pillar left sprite",
    )

    # Insert PillarRight before Glow under StartPortal
    start_right = make_pillar_go(
        9100000041, 9100000042, 9100000043, "PillarRight", 421228357, 0.85, 1.15, 0.38, start_sand
    )
    text = replace_once(
        text,
        "--- !u!1 &9100000021\nGameObject:",
        start_right + "--- !u!1 &9100000021\nGameObject:",
        "insert start pillar right",
    )

    # Start glow → golden hour
    text = replace_once(
        text,
        "  m_Color: {r: 0.98, g: 0.45, b: 0.32, a: 0.85}",
        "  m_Color: {r: 1, g: 0.72, b: 0.35, a: 0.85}",
        "start glow",
    )

    # --- EndPortal children + PillarLeft/Right + PalmTree ---
    text = replace_once(
        text,
        """  m_Children:
  - {fileID: 9200000012}
  - {fileID: 9200000022}
  - {fileID: 9200000032}
  m_Father: {fileID: 311588741}""",
        """  m_Children:
  - {fileID: 9200000012}
  - {fileID: 9200000042}
  - {fileID: 9200000022}
  - {fileID: 9200000032}
  m_Father: {fileID: 311588741}""",
        "end portal children",
    )
    text = replace_once(
        text,
        """  m_Name: Archway
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &9200000012
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 9200000011}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 1.1, z: 0.1}
  m_LocalScale: {x: 0.6, y: 0.6, z: 1}""",
        """  m_Name: PillarLeft
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &9200000012
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 9200000011}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: -0.9, y: 1.2, z: 0.1}
  m_LocalScale: {x: 0.42, y: 0.42, z: 1}""",
        "end pillar left xf",
    )
    text = replace_once(
        text,
        f"""  m_SortingOrder: 1
  m_Sprite: {{fileID: 21300000, guid: {ARCHWAY_GUID}, type: 3}}
  m_Color: {{r: 0.33, g: 0.80, b: 0.95, a: 1}}
  m_FlipX: 0
  m_FlipY: 0
  m_DrawMode: 0
  m_Size: {{x: 4.48, y: 4.27}}""",
        f"""  m_SortingOrder: 1
  m_Sprite: {{fileID: 21300000, guid: {PILLAR_GUID}, type: 3}}
  m_Color: {end_marble}
  m_FlipX: 0
  m_FlipY: 0
  m_DrawMode: 0
  m_Size: {{x: 2.2, y: 6.12}}""",
        "end pillar left sprite",
    )

    end_right = make_pillar_go(
        9200000041, 9200000042, 9200000043, "PillarRight", 480004327, 0.9, 1.2, 0.42, end_marble
    )
    text = replace_once(
        text,
        "--- !u!1 &9200000021\nGameObject:",
        end_right + "--- !u!1 &9200000021\nGameObject:",
        "insert end pillar right",
    )

    text = replace_once(
        text,
        "  m_Color: {r: 0.33, g: 0.80, b: 0.95, a: 0.9}",
        "  m_Color: {r: 1, g: 0.55, b: 0.32, a: 0.9}",
        "end glow",
    )

    # Crystal -> PalmTree
    text = replace_once(
        text,
        """  m_Name: Crystal
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &9200000032
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 9200000031}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 1.35, z: -0.05}
  m_LocalScale: {x: 0.45, y: 0.45, z: 1}""",
        """  m_Name: PalmTree
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &9200000032
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 9200000031}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 1.55, z: -0.05}
  m_LocalScale: {x: 0.28, y: 0.28, z: 1}""",
        "end palm xf",
    )
    text = replace_once(
        text,
        f"""  m_SortingOrder: 2
  m_Sprite: {{fileID: 21300000, guid: {CRYSTAL_GUID}, type: 3}}
  m_Color: {{r: 1, g: 1, b: 1, a: 1}}
  m_FlipX: 0
  m_FlipY: 0
  m_DrawMode: 0
  m_Size: {{x: 1, y: 1}}""",
        f"""  m_SortingOrder: 2
  m_Sprite: {{fileID: 21300000, guid: {PALM_GUID}, type: 3}}
  m_Color: {{r: 1, g: 1, b: 1, a: 1}}
  m_FlipX: 0
  m_FlipY: 0
  m_DrawMode: 0
  m_Size: {{x: 4.17, y: 6.78}}""",
        "end palm sprite",
    )

    assert ARCHWAY_GUID not in text, "Archway sprite still present in Level1"
    assert "m_Name: Archway" not in text, "Archway GO still present in Level1"
    assert "m_Name: Crystal" not in text, "Crystal GO still present in Level1"
    return text


def patch_start_prefab(text: str) -> str:
    start_sand = "{r: 1, g: 0.90, b: 0.72, a: 1}"
    text = replace_once(
        text,
        """  m_Children:
  - {fileID: 1000000012}
  - {fileID: 1000000022}
  - {fileID: 1000000032}
  m_Father: {fileID: 0}""",
        """  m_Children:
  - {fileID: 1000000012}
  - {fileID: 1000000042}
  - {fileID: 1000000022}
  - {fileID: 1000000032}
  m_Father: {fileID: 0}""",
        "start prefab children",
    )
    text = replace_once(
        text,
        """  m_Name: Archway
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &1000000012
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1000000011}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 1.1, z: 0.1}
  m_LocalScale: {x: 0.55, y: 0.55, z: 1}""",
        """  m_Name: PillarLeft
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &1000000012
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1000000011}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: -0.85, y: 1.15, z: 0.1}
  m_LocalScale: {x: 0.38, y: 0.38, z: 1}""",
        "start prefab pillar left xf",
    )
    text = replace_once(
        text,
        f"""  m_SortingOrder: 1
  m_Sprite: {{fileID: 21300000, guid: {ARCHWAY_GUID}, type: 3}}
  m_Color: {{r: 0.98, g: 0.45, b: 0.32, a: 1}}
  m_FlipX: 0
  m_FlipY: 0
  m_DrawMode: 0
  m_Size: {{x: 4.48, y: 4.27}}""",
        f"""  m_SortingOrder: 1
  m_Sprite: {{fileID: 21300000, guid: {PILLAR_GUID}, type: 3}}
  m_Color: {start_sand}
  m_FlipX: 0
  m_FlipY: 0
  m_DrawMode: 0
  m_Size: {{x: 2.2, y: 6.12}}""",
        "start prefab pillar sprite",
    )
    right = make_pillar_go(
        1000000041, 1000000042, 1000000043, "PillarRight", 1000000002, 0.85, 1.15, 0.38, start_sand
    )
    # Prefab sprite renderers have extra URP fields — keep inserted GO compatible with scene style.
    text = replace_once(
        text,
        "--- !u!1 &1000000021\nGameObject:",
        right + "--- !u!1 &1000000021\nGameObject:",
        "start prefab insert right pillar",
    )
    text = replace_once(
        text,
        "  m_Color: {r: 0.98, g: 0.45, b: 0.32, a: 0.85}",
        "  m_Color: {r: 1, g: 0.72, b: 0.35, a: 0.85}",
        "start prefab glow",
    )
    assert ARCHWAY_GUID not in text
    return text


def patch_end_prefab(text: str) -> str:
    end_marble = "{r: 1, g: 0.94, b: 0.82, a: 1}"
    text = replace_once(
        text,
        """  m_Children:
  - {fileID: 2000000012}
  - {fileID: 2000000022}
  - {fileID: 2000000032}
  m_Father: {fileID: 0}""",
        """  m_Children:
  - {fileID: 2000000012}
  - {fileID: 2000000042}
  - {fileID: 2000000022}
  - {fileID: 2000000032}
  m_Father: {fileID: 0}""",
        "end prefab children",
    )
    text = replace_once(
        text,
        """  m_Name: Archway
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &2000000012
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 2000000011}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 1.1, z: 0.1}
  m_LocalScale: {x: 0.6, y: 0.6, z: 1}""",
        """  m_Name: PillarLeft
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &2000000012
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 2000000011}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: -0.9, y: 1.2, z: 0.1}
  m_LocalScale: {x: 0.42, y: 0.42, z: 1}""",
        "end prefab pillar left xf",
    )
    text = replace_once(
        text,
        f"""  m_SortingOrder: 1
  m_Sprite: {{fileID: 21300000, guid: {ARCHWAY_GUID}, type: 3}}
  m_Color: {{r: 0.33, g: 0.80, b: 0.95, a: 1}}
  m_FlipX: 0
  m_FlipY: 0
  m_DrawMode: 0
  m_Size: {{x: 4.48, y: 4.27}}""",
        f"""  m_SortingOrder: 1
  m_Sprite: {{fileID: 21300000, guid: {PILLAR_GUID}, type: 3}}
  m_Color: {end_marble}
  m_FlipX: 0
  m_FlipY: 0
  m_DrawMode: 0
  m_Size: {{x: 2.2, y: 6.12}}""",
        "end prefab pillar sprite",
    )
    right = make_pillar_go(
        2000000041, 2000000042, 2000000043, "PillarRight", 2000000002, 0.9, 1.2, 0.42, end_marble
    )
    text = replace_once(
        text,
        "--- !u!1 &2000000021\nGameObject:",
        right + "--- !u!1 &2000000021\nGameObject:",
        "end prefab insert right pillar",
    )
    text = replace_once(
        text,
        "  m_Color: {r: 0.33, g: 0.80, b: 0.95, a: 0.9}",
        "  m_Color: {r: 1, g: 0.55, b: 0.32, a: 0.9}",
        "end prefab glow",
    )
    text = replace_once(
        text,
        """  m_Name: Crystal
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &2000000032
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 2000000031}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 1.35, z: -0.05}
  m_LocalScale: {x: 0.45, y: 0.45, z: 1}""",
        """  m_Name: PalmTree
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &2000000032
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 2000000031}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 1.55, z: -0.05}
  m_LocalScale: {x: 0.28, y: 0.28, z: 1}""",
        "end prefab palm xf",
    )
    text = replace_once(
        text,
        f"""  m_SortingOrder: 2
  m_Sprite: {{fileID: 21300000, guid: {CRYSTAL_GUID}, type: 3}}
  m_Color: {{r: 1, g: 1, b: 1, a: 1}}
  m_FlipX: 0
  m_FlipY: 0
  m_DrawMode: 0
  m_Size: {{x: 1, y: 1}}""",
        f"""  m_SortingOrder: 2
  m_Sprite: {{fileID: 21300000, guid: {PALM_GUID}, type: 3}}
  m_Color: {{r: 1, g: 1, b: 1, a: 1}}
  m_FlipX: 0
  m_FlipY: 0
  m_DrawMode: 0
  m_Size: {{x: 4.17, y: 6.78}}""",
        "end prefab palm sprite",
    )
    assert ARCHWAY_GUID not in text
    assert CRYSTAL_GUID not in text
    return text


def patch_post(text: str) -> str:
    text = replace_once(
        text,
        "  tint:\n    m_OverrideState: 1\n    m_Value: {r: 0.55, g: 0.85, b: 1, a: 1}",
        "  tint:\n    m_OverrideState: 1\n    m_Value: {r: 1, g: 0.85, b: 0.55, a: 1}",
        "bloom tint",
    )
    text = replace_once(
        text,
        "  color:\n    m_OverrideState: 1\n    m_Value: {r: 0.15, g: 0.05, b: 0.28, a: 1}",
        "  color:\n    m_OverrideState: 1\n    m_Value: {r: 0.28, g: 0.12, b: 0.08, a: 1}",
        "vignette color",
    )
    text = replace_once(
        text,
        "  intensity:\n    m_OverrideState: 1\n    m_Value: 0.22\n  smoothness:",
        "  intensity:\n    m_OverrideState: 1\n    m_Value: 0.12\n  smoothness:",
        "vignette intensity",
    )
    return text


def main() -> None:
    level = LEVEL.read_text(encoding="utf-8")
    level = patch_level_clean(level)
    LEVEL.write_text(level, encoding="utf-8")
    print("Level1.unity updated")

    start = START_PREFAB.read_text(encoding="utf-8")
    START_PREFAB.write_text(patch_start_prefab(start), encoding="utf-8")
    print("StartPortal.prefab updated")

    end = END_PREFAB.read_text(encoding="utf-8")
    END_PREFAB.write_text(patch_end_prefab(end), encoding="utf-8")
    print("EndPortal.prefab updated")

    post = POST.read_text(encoding="utf-8")
    POST.write_text(patch_post(post), encoding="utf-8")
    print("PostProcessVolume.asset updated")


if __name__ == "__main__":
    main()
