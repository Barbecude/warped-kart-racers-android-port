import glob
import os
import re
from collections import defaultdict

DUMP_PATH = "il2cpp_dump/dump.cs"
SCRIPTS_ROOT = "ripped_unity_project/ExportedProject/Assets/Scripts"
ATLAS_ROOT = os.path.join(SCRIPTS_ROOT, "Atlas")

ATLAS_USINGS = """using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using Atlas.Analytics;
using Atlas.Arcade;
using Atlas.Audio;
using Atlas.Contexts;
using Atlas.Debugging;
using Atlas.Definitions;
using Atlas.FrontEnd;
using Atlas.Gameplay;
using Atlas.Gameplay.FTUE;
using Atlas.Gameplay.Kart;
using Atlas.Gameplay.Pickups;
using Atlas.Gameplay.Player;
using Atlas.Gameplay.Usables;
using Atlas.Geometry;
using Atlas.Helpers;
using Atlas.Input;
using Atlas.League;
using Atlas.Lighting;
using Atlas.Maps;
using Atlas.Maths;
using Atlas.Networking;
using Atlas.Rendering;
using Atlas.Save;
using Atlas.Settings;
using Atlas.Stats;
using Atlas.UI;
using Atlas.UI.League;
using Atlas.UI.Screens;
using Cinemachine;
using Code.Atlas.Geometry;
using Core.Actors;
using Core.Analytics;
using Core.Application;
using Core.Assets;
using Core.Audio;
using Core.Cameras;
using Core.Containers;
using Core.Contexts;
using Core.DebugMenu;
using Core.Definitions;
using Core.Environment;
using Core.Input;
using Core.Localisation;
using Core.Networking;
using Core.Scenes;
using Core.Services;
using Core.Settings;
using Core.StateManagement;
using Core.UI2;
using DG.Tweening;
using FMOD;
using FMOD.Studio;
using TMPro;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Experimental.Rendering;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.Timeline;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;
using Network = Atlas.Networking.Network;
using NetworkPlayer = Core.Networking.NetworkPlayer;
using ProfilerMarker = Unity.Profiling.ProfilerMarker;
using NetworkEventStanding = Core.Networking.NetworkEventStanding;
using EventInstance = FMOD.Studio.EventInstance;
using Random = Unity.Mathematics.Random;
using Usable = Atlas.Gameplay.Usables.Usable;
"""

PROTECTED_PARTS = (
    os.sep + "Kart" + os.sep,
    os.sep + "Usables" + os.sep,
    os.sep + "Save" + os.sep,
)

PROTECTED_FILES = {
    "AtlasPoolCreator.cs",
    "PauseManager.cs",
    "ContextManagerExtensions.cs",
    "ContextManagerTransitions.cs",
    "AtlasActorGroupCreator.cs",
    "AtlasAudioManager.cs",
    "MusicManager.cs",
    "UIAudio.cs",
    "AtlasAssetBucketUtils.cs",
    "AtlasAnalyticsManager.cs",
    "DriftBoostType.cs",
}


def strip_generic(name):
    return re.sub(r"<[^>]+>", "", name).strip()


def parse_dump():
    with open(DUMP_PATH, "r", encoding="utf-8", errors="replace") as f:
        text = f.read()

    blocks = re.split(r"\n(?=// Namespace:)", text)
    types = defaultdict(list)
    seen_top = set()
    nested = defaultdict(list)

    for blk in blocks:
        m_ns = re.match(r"// Namespace:[ \t]*(.*)", blk)
        if not m_ns:
            continue
        ns = m_ns.group(1).strip()
        m_hdr = re.search(
            r"^(public|internal|private|protected)?\s*(static|abstract|sealed)?\s*(class|struct|enum|interface)\s+([^\s/{:<]+(?:\s*<[^>]+>)?)(?:\s*:\s*([^{/\n]+))?",
            blk,
            re.MULTILINE,
        )
        if not m_hdr:
            continue
        vis = m_hdr.group(1) or "public"
        mod = m_hdr.group(2) or ""
        kind = m_hdr.group(3)
        raw_name = m_hdr.group(4).strip()
        bases = re.sub(r"//.*", "", (m_hdr.group(5) or "")).strip()
        if "$" in raw_name or "__StaticArrayInitTypeSize" in raw_name or "`" in raw_name or "<>" in raw_name or "c__DisplayClass" in raw_name:
            continue
        if raw_name.startswith("<") or (".<" in raw_name):
            continue
        leaf_name = raw_name.split(".")[-1]
        if not re.match(r"^[A-Za-z_][A-Za-z0-9_]*(?:\s*<[^>]+>)?$", leaf_name):
            continue
        entry = {
            "ns": ns,
            "vis": vis,
            "mod": mod,
            "kind": kind,
            "name": raw_name,
            "short_base": strip_generic(raw_name),
            "bases": bases,
            "raw": blk,
        }
        if "." in raw_name:
            parent_full = raw_name.rsplit(".", 1)[0]
            nested[strip_generic(parent_full)].append(entry)
            nested[parent_full].append(entry)
        else:
            sb = entry["short_base"]
            if (ns, raw_name) not in seen_top:
                seen_top.add((ns, raw_name))
                types[sb].append(entry)
    return types, nested


def clean_type(t):
    t = t.strip()
    t = re.sub(r"\bNullable<([^>]+)>", r"\1?", t)
    t = t.replace("FixedString32Bytes", "FixedString32")
    t = t.replace("Random.State", "UnityEngine.Random.State")
    return t


def fix_float_literal(line):
    # Add 'f' suffix to float constants lacking 'f'
    m = re.match(r"^((?:public|private|protected|internal|const|static|readonly|\s)+float\s+[A-Za-z_][A-Za-z0-9_]*\s*=\s*)(-?\d+(?:\.\d+)?(?:[eE][+-]?\d+)?)(;)$", line)
    if m:
        return f"{m.group(1)}{m.group(2)}f{m.group(3)}"
    return line


def emit_enum(entry, short_name=None):
    nm = short_name or entry["name"]
    lines = [f"public enum {nm}", "{"]
    for m in re.finditer(r"public const [^\s]+ ([^\s=]+)\s*=\s*(-?\d+);", entry["raw"]):
        lines.append(f"\t{m.group(1)} = {m.group(2)},")
    lines.append("}")
    return lines


def extract_fields(raw):
    fields = []
    in_fields = False
    is_ser = False
    for line in raw.splitlines():
        s = line.strip()
        if s == "// Fields":
            in_fields = True
            continue
        if s in ("// Properties", "// Methods"):
            break
        if not in_fields:
            continue
        if "[SerializeField]" in s:
            is_ser = True
            continue
        if s.startswith("[") or s.startswith("//") or not s:
            continue
        s_clean = re.sub(r"\s*//.*", "", s).strip()
        if not s_clean.endswith(";"):
            is_ser = False
            continue
        if s_clean.startswith("<") or "k__BackingField" in s_clean or "$" in s_clean or "value__" in s_clean or "*" in s_clean or "fixed " in s_clean:
            is_ser = False
            continue
        if re.search(r'\b[A-Za-z_][A-Za-z0-9_]*\s*<', s_clean) is None and "<" in s_clean:
            is_ser = False
            continue
        s_clean = clean_type(s_clean)
        s_clean = fix_float_literal(s_clean)
        # Ensure readonly fields aren't uninitialized if static/const issues
        fields.append(("[SerializeField] " + s_clean) if is_ser else s_clean)
        is_ser = False
    return fields


def extract_properties(raw, is_abstract_type=False):
    props = []
    in_props = False
    for line in raw.splitlines():
        s = line.strip()
        if s == "// Properties":
            in_props = True
            continue
        if s == "// Methods":
            break
        if not in_props or not s or s.startswith("//") or s.startswith("["):
            continue
        m = re.match(
            r"^(public|protected|internal|private)\s+(?:(virtual|override|abstract|static|new|sealed)\s+)*(.+?)\s+([A-Za-z_][A-Za-z0-9_]*)\s*\{\s*(get;\s*)?(set;\s*)?\}$",
            s,
        )
        if m:
            vis, mod, typ, pname, has_get, has_set = m.groups()
            typ = clean_type(typ)
            if "<" in typ and ">" not in typ:
                continue
            acc = []
            if mod == "abstract" and is_abstract_type:
                if has_get:
                    acc.append("get;")
                if has_set:
                    acc.append("set;")
                mod_str = "abstract "
            else:
                if has_get:
                    acc.append("get => default;")
                if has_set:
                    acc.append("set { }")
                mod_str = (mod + " ") if mod in ("static", "override", "virtual") else ""
            if acc:
                props.append(f"{vis} {mod_str}{typ} {pname} {{ {' '.join(acc)} }}")
    return props


def extract_methods(raw, class_short_name, is_abstract_type=False):
    methods = []
    in_methods = False
    seen = set()
    for line in raw.splitlines():
        s = line.strip()
        if s == "// Methods":
            in_methods = True
            continue
        if not in_methods or not s or s.startswith("//") or s.startswith("[") or s == "}":
            continue
        is_abs_sig = s.endswith(");")
        if not s.endswith("{ }") and not is_abs_sig:
            continue
        sig = s[:-1].strip() if is_abs_sig else s[:-3].strip()
        if any(x in sig for x in ("get_", "set_", "add_", "remove_", "op_", ".ctor", ".cctor", "$", "*")):
            continue
        # Skip generic method declarations like Foo<T>(...) if tricky
        m = re.match(
            r"^(public|protected|internal|private)\s+((?:static|virtual|override|abstract|sealed|new)\s+)*(.+?)\s+([A-Za-z_][A-Za-z0-9_]*(?:<[^>]+>)?)\s*\((.*)\)$",
            sig,
        )
        if not m:
            continue
        vis, mods, ret, mname, params = m.groups()
        if strip_generic(mname) == class_short_name:
            continue
        if "<" in mname:
            continue
        mods = (mods or "").strip()
        ret = clean_type(ret)
        params = clean_type(params)
        if "= " in params:
            params = re.sub(r"\s*=\s*[^,)]+", "", params)
        key = (mname, params)
        if key in seen:
            continue
        seen.add(key)
        mod_str = (mods + " ") if mods else ""
        if is_abs_sig and "abstract" in mods and is_abstract_type:
            methods.append(f"{vis} {mod_str}{ret} {mname}({params});")
            continue
        if "abstract" in mods and not is_abstract_type:
            mods = re.sub(r"\babstract\b", "virtual", mods).strip()
            mod_str = (mods + " ") if mods else ""
        out_inits = []
        for pm in re.finditer(r"\bout\s+[^\s]+\s+([A-Za-z_][A-Za-z0-9_]*)", params):
            out_inits.append(f"{pm.group(1)} = default;")
        body_prefix = " ".join(out_inits) + (" " if out_inits else "")
        if ret == "void":
            methods.append(f"{vis} {mod_str}void {mname}({params}) {{ {body_prefix}}}")
        elif ret.startswith("ref "):
            methods.append(f"{vis} {mod_str}{ret} {mname}({params}) {{ {body_prefix}throw new NotImplementedException(); }}")
        else:
            methods.append(f"{vis} {mod_str}{ret} {mname}({params}) {{ {body_prefix}return default; }}")
    return methods


def emit_type_body(entry, nested, indent):
    lines = []
    kind = entry["kind"]
    short_name = entry["name"].split(".")[-1]
    short_base = strip_generic(short_name)

    if kind == "enum":
        for el in emit_enum(entry, short_name):
            lines.append(f"{indent}{el}")
        return lines

    if "MulticastDelegate" in entry["bases"]:
        # Emit delegate signature from Invoke method
        m_inv = re.search(r"public virtual ([^\s]+(?:<[^>]+>)?)\s+Invoke\(([^)]*)\)", entry["raw"])
        if m_inv:
            ret, params = clean_type(m_inv.group(1)), clean_type(m_inv.group(2))
            lines.append(f"{indent}public delegate {ret} {short_name}({params});")
        else:
            lines.append(f"{indent}public delegate void {short_name}();")
        return lines

    bases = entry["bases"]
    if bases:
        b_list = [b.strip() for b in bases.split(",") if b.strip() not in ("Object", "ValueType", "Enum")]
        bases = ", ".join(b_list)
    base_str = f" : {bases}" if bases else ""
    mod = (entry["mod"] + " ") if entry["mod"] in ("static", "abstract", "sealed") else ""
    is_abs = (entry["mod"] == "abstract")

    if kind == "struct":
        lines.append(f"{indent}[Serializable]")
        lines.append(f"{indent}public struct {short_name}{base_str}")
    elif kind == "interface":
        lines.append(f"{indent}public interface {short_name}{base_str}")
    else:
        lines.append(f"{indent}public {mod}class {short_name}{base_str}")
    lines.append(f"{indent}{{")

    # Emit nested types (non-duplicate)
    emitted_nested = set()
    for n in nested.get(entry["name"], []) + nested.get(entry["short_base"], []):
        if n["name"].count(".") == entry["name"].count(".") + 1:
            n_short = strip_generic(n["name"].split(".")[-1])
            if n_short in emitted_nested:
                continue
            emitted_nested.add(n_short)
            lines.extend(emit_type_body(n, nested, indent + "\t"))

    emitted_methods = extract_methods(entry["raw"], short_base, is_abstract_type=is_abs) if kind != "interface" else []
    if kind != "interface":
        for f in extract_fields(entry["raw"]):
            lines.append(f"{indent}\t{f}")
        for p in extract_properties(entry["raw"], is_abstract_type=is_abs):
            lines.append(f"{indent}\t{p}")
        for m in emitted_methods:
            lines.append(f"{indent}\t{m}")
    else:
        # Interface methods/properties
        for p in extract_properties(entry["raw"], is_abstract_type=True):
            lines.append(f"{indent}\t{p.replace('public ', '').replace('abstract ', '')}")

    if kind == "struct" and not any("Execute(" in m for m in emitted_methods):
        if "IJobParallelFor" in bases:
            lines.append(f"{indent}\tpublic void Execute(int index) {{ }}")
        elif "IJob" in bases:
            lines.append(f"{indent}\tpublic void Execute() {{ }}")

    lines.append(f"{indent}}}")
    return lines


def generate_file(entries, nested):
    # Prefer Atlas/Core namespaces if multiple namespaces share a short name
    atlas_entries = [e for e in entries if e["ns"].startswith(("Atlas", "Core")) or e["ns"] == ""]
    chosen = atlas_entries if atlas_entries else entries
    # Group by namespace
    by_ns = defaultdict(list)
    for e in chosen:
        by_ns[e["ns"]].append(e)
    lines = [ATLAS_USINGS]
    for ns, ns_entries in by_ns.items():
        if ns:
            lines.append(f"namespace {ns}\n{{")
        indent = "\t" if ns else ""
        for entry in ns_entries:
            lines.extend(emit_type_body(entry, nested, indent))
        if ns:
            lines.append("}")
    return "\n".join(lines) + "\n"


def is_skeleton_file(txt):
    return "using Object = UnityEngine.Object;" in txt


def main():
    types, nested = parse_dump()
    updated = 0
    for path in glob.glob(os.path.join(ATLAS_ROOT, "**", "*.cs"), recursive=True):
        if any(part in path for part in PROTECTED_PARTS):
            continue
        if os.path.basename(path) in PROTECTED_FILES:
            continue
        with open(path, "r", encoding="utf-8", errors="replace") as f:
            txt = f.read()
        if not is_skeleton_file(txt):
            continue
        base = os.path.splitext(os.path.basename(path))[0]
        if base in types:
            code = generate_file(types[base], nested)
            with open(path, "w", encoding="utf-8") as f:
                f.write(code)
            updated += 1
    print(f"Updated {updated} Atlas skeleton files with full usings, generics, nested types, and float suffixes!")


if __name__ == "__main__":
    main()
