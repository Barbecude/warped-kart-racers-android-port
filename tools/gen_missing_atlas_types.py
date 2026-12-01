import glob
import os
import re
from collections import defaultdict
from tools.fix_atlas_compile import (
    ATLAS_ROOT,
    ATLAS_USINGS,
    PROTECTED_FILES,
    PROTECTED_PARTS,
    emit_type_body,
    generate_file,
    parse_dump,
    strip_generic,
)

MISSING_NAMES = {
    "ArcadeRewardsData",
    "AtlasCameras",
    "AtlasDefinitions",
    "AtlasShaders",
    "AtlasStats",
    "AtlasUIManager",
    "ConditionLocKeyPair",
    "DailyChallengeDifficultyValue",
    "DailyChallengeManager",
    "Date",
    "DateRange",
    "DebugBucketDisplay",
    "DistanceAlongPolyLineJob",
    "EventDefinition",
    "FTUEManager",
    "FTUEStageDefinition",
    "FeatureableMap",
    "FindClosestPointOnPolyLineJob",
    "FrontEndCameraEntry",
    "FrontEndKartInfo",
    "GameContextDefinition",
    "GameContextPlayerEvents",
    "HomeScreenIPSetup",
    "HostMigrationTransitionManager",
    "IPoolableObject",
    "IntroTimings",
    "KartLoadout",
    "LeaderboardSuffixLocIDs",
    "LeagueCharacterPosition",
    "LeagueLeaderboardEntryBehaviour",
    "LeagueManager",
    "LeagueStarsBoxManager",
    "LightVolumeParams",
    "LobbyPlayer",
    "LogHandler",
    "MPErrorManager",
    "MatchMakingManager",
    "MessageBoxManager",
    "MigrationKartData",
    "ModalData",
    "Network",
    "NiceRandomSelection",
    "NotificationBoxManager",
    "PickupTableItem",
    "PickupTableRow",
    "PlayerRankingPair",
    "PolyLinePointBurst",
    "PostProcessingManager",
    "RaceAIRubberBandingRule",
    "RaceKnot",
    "RaceKnotBurst",
    "RacePolyLineBurst",
    "RacePolyLineCache",
    "RaceSplineBurstData",
    "RaceSplineBurstJobResult",
    "RaceSplineProbability",
    "RaceSplineSwitchConfig",
    "RaceSplineSwitchLoop",
    "RandomDefinitionIDPool",
    "RandomPoolByDefinitionID",
    "RankColorData",
    "RankLocalisationData",
    "RankSpriteData",
    "RepresentationViewBehaviour",
    "RotationDate",
    "RotationEntry",
    "SeasonsManager",
    "SpeechParam",
    "ToastManager",
    "ToolTipManager",
    "TopBarManager",
    "TransformData",
    "TransitionManager",
    "UnlockManager",
    "AchievementManager",
    "UpdateMessageData",
    "UsableDefinition",
    "UsableManagerEvents",
    "VFXTriggerSpeedRange",
    "VotingManager",
}


def main():
    types, nested = parse_dump()

    # 1. Regenerate existing tiny stub files in Atlas/ that match dump.cs
    all_atlas_cs = {}
    for path in glob.glob(os.path.join(ATLAS_ROOT, "**", "*.cs"), recursive=True):
        base = os.path.splitext(os.path.basename(path))[0]
        all_atlas_cs[base] = path

    regen_count = 0
    for name in sorted(MISSING_NAMES):
        if name in all_atlas_cs and name in types:
            path = all_atlas_cs[name]
            if any(part in path for part in PROTECTED_PARTS) or os.path.basename(path) in PROTECTED_FILES:
                continue
            code = generate_file(types[name], nested)
            with open(path, "w", encoding="utf-8") as f:
                f.write(code)
            regen_count += 1

    # 2. Emit any MISSING_NAMES that have NO .cs file in Scripts/
    all_scripts_cs = {
        os.path.splitext(os.path.basename(p))[0]
        for p in glob.glob("ripped_unity_project/ExportedProject/Assets/Scripts/**/*.cs", recursive=True)
    }

    by_ns = defaultdict(list)
    emitted = []
    for name in sorted(MISSING_NAMES):
        if name in all_scripts_cs:
            continue
        if name not in types:
            continue
        entries = [e for e in types[name] if e["ns"].startswith("Atlas") or e["ns"] == ""]
        if not entries:
            entries = types[name]
        for e in entries:
            by_ns[e["ns"]].append(e)
            emitted.append(f"{e['ns']}.{e['name']}")

    lines = [ATLAS_USINGS]
    for ns, ns_entries in sorted(by_ns.items()):
        if ns:
            lines.append(f"namespace {ns}\n{{")
        indent = "\t" if ns else ""
        for e in ns_entries:
            lines.extend(emit_type_body(e, nested, indent))
        if ns:
            lines.append("}")

    out_path = os.path.join(ATLAS_ROOT, "Atlas", "Atlas_Missing_Types.cs")
    with open(out_path, "w", encoding="utf-8") as f:
        f.write("\n".join(lines) + "\n")

    print(f"Regenerated {regen_count} existing stub files; emitted {len(emitted)} missing types into Atlas_Missing_Types.cs")


if __name__ == "__main__":
    main()
