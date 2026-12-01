import collections
import re
import sys

log_path = sys.argv[1] if len(sys.argv) > 1 else "tools/unity_compile_check5.log"
errs = sorted(set(l.strip() for l in open(log_path, encoding="utf-8", errors="ignore") if "error CS" in l))
codes = collections.Counter()
cs0246 = collections.Counter()
files = collections.Counter()
samples_by_code = collections.defaultdict(list)

for e in errs:
    m_code = re.search(r"error (CS\d+):", e)
    code = m_code.group(1) if m_code else "OTHER"
    codes[code] += 1
    if len(samples_by_code[code]) < 8:
        samples_by_code[code].append(e)
    m_file = re.match(r"^([^(]+)\(", e)
    if m_file:
        files[m_file.group(1)] += 1
    m_type = re.search(r"name '([^']+)' could not be found", e)
    if m_type:
        cs0246[m_type.group(1)] += 1

print("Total unique errors:", len(errs))
print("\nBy error code:")
for c, n in codes.most_common(15):
    print(f"  {c}: {n}")
    for s in samples_by_code[c][:4]:
        print(f"     {s}")

print("\nTop 40 CS0246 missing types:")
for t, n in cs0246.most_common(40):
    print(f"  {t}: {n}")

print("\nTop 25 files by error count:")
for f, n in files.most_common(25):
    print(f"  {n:4d}  {f}")

import glob, os
all_cs = {os.path.splitext(os.path.basename(p))[0]: p for p in glob.glob("ripped_unity_project/ExportedProject/Assets/Scripts/**/*.cs", recursive=True)}
no_file = [t for t in sorted(cs0246) if t.split("<")[0] not in all_cs]
has_file = [t for t in sorted(cs0246) if t.split("<")[0] in all_cs]
print(f"\nCS0246 with .cs file ({len(has_file)}):", has_file[:30])
print(f"\nCS0246 WITHOUT .cs file ({len(no_file)}):", no_file[:50])
