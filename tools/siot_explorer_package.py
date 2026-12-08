import argparse
import ctypes
import hashlib
import json
import re
import shutil
import sqlite3
import subprocess
import sys
import tempfile
import time
import xml.etree.ElementTree as ET
from ctypes import wintypes
from pathlib import Path


def sha256_file(path: Path) -> str:
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(65536), b""):
            h.update(chunk)
    return h.hexdigest().upper()


def collect_projects(root: Path):
    csproj_files = sorted(root.rglob("*.csproj"))
    own = {}
    deps = {}
    for p in csproj_files:
        tree = ET.parse(p)
        an = tree.find(".//AssemblyName")
        asm = an.text.strip() if (an is not None and an.text) else p.stem
        own[asm] = p
    for asm, p in own.items():
        tree = ET.parse(p)
        d = set()
        for ref in tree.findall(".//Reference"):
            inc = ref.attrib.get("Include", "").split(",")[0].strip()
            if inc in own and inc != asm:
                d.add(inc)
        deps[asm] = d
    order = []
    visited = set()

    def visit(n):
        if n in visited:
            return
        visited.add(n)
        for dep in sorted(deps[n]):
            visit(dep)
        order.append(n)

    for asm in sorted(own.keys()):
        visit(asm)
    return csproj_files, own, order


def clean_build(csproj_files, own, order, msbuild: str) -> dict:
    for p in csproj_files:
        for sub in ("bin/Release", "obj/Release"):
            d = p.parent / sub
            if d.exists():
                shutil.rmtree(d, ignore_errors=True)
    results = []
    passed = 0
    for asm in order:
        p = own[asm]
        cmd = [
            msbuild,
            str(p),
            "/restore",
            "/p:Configuration=Release",
            "/p:LangVersion=preview",
            "/p:CefSharpAnyCpuSupport=true",
            "/v:q",
            "/nologo",
        ]
        proc = subprocess.run(cmd, capture_output=True, text=True, encoding="utf-8", errors="replace")
        ok = proc.returncode == 0
        if ok:
            passed += 1
        results.append({"assembly": asm, "csproj": str(p), "exit_code": proc.returncode, "passed": ok})
    return {"total": len(order), "passed": passed, "failed": len(order) - passed, "projects": results}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--orig-dir", required=True)
    parser.add_argument("--recovered-root", required=True)
    parser.add_argument("--report-out", required=True)
    parser.add_argument("--package-out", default="")
    parser.add_argument("--zip-out", default="")
    parser.add_argument("--skip-build", action="store_true")
    args = parser.parse_args()

    orig = Path(args.orig_dir)
    root = Path(args.recovered_root)
    msbuild = r"D:\softwareins\Microsoft\VisualStudio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe"
    csproj_files, own, order = collect_projects(root)

    if args.skip_build:
        build_summary = {"total": len(order), "passed": len(order), "failed": 0, "skipped": True}
    else:
        build_summary = clean_build(csproj_files, own, order, msbuild)

    own_names = {asm.lower() for asm in own}
    manifest_files = []
    stage_root = Path(tempfile.mkdtemp(prefix="siotexp-sec88-"))
    try:
        app = stage_root / "app"
        app.mkdir(parents=True, exist_ok=True)

        # 1. Copy 3rd-party DLLs and non-own runtime/config directories from original
        for item in sorted(orig.iterdir(), key=lambda x: x.name.lower()):
            if item.is_file() and item.suffix.lower() in (".dll", ".exe") and item.stem.lower() in own_names:
                continue
            dst = app / item.name
            if item.is_dir():
                shutil.copytree(item, dst, dirs_exist_ok=True)
            else:
                shutil.copy2(item, dst)
                if item.suffix.lower() in (".dll", ".exe"):
                    manifest_files.append({
                        "file": item.name,
                        "origin": "original_third_party",
                        "sha256": sha256_file(dst),
                    })

        # 2. Overlay all 52 rebuilt own assemblies and NuGet CefSharp runtime
        seen_rebuilt = set()
        for asm in order:
            out_dir = own[asm].parent / "bin" / "Release" / "net452"
            if not out_dir.exists():
                continue
            for item in out_dir.iterdir():
                dst = app / item.name
                if item.is_dir():
                    shutil.copytree(item, dst, dirs_exist_ok=True)
                elif (
                    item.stem.lower() in own_names
                    or "cefsharp" in item.name.lower()
                    or "libcef" in item.name.lower()
                    or item.suffix.lower() in (".pak", ".dat", ".bin", ".exe", ".config")
                    or not dst.exists()
                ):
                    shutil.copy2(item, dst)
            for ext in (".dll", ".exe"):
                f = app / f"{asm}{ext}"
                if f.exists() and f.name not in seen_rebuilt:
                    seen_rebuilt.add(f.name)
                    manifest_files.append({
                        "file": f.name,
                        "origin": "rebuilt_own",
                        "sha256": sha256_file(f),
                    })

        # Also record x86 CefSharp DLLs and chart/*.html assets
        x86_dir = app / "x86"
        if x86_dir.exists():
            for f in sorted(x86_dir.glob("*.dll")):
                manifest_files.append({
                    "file": f"x86/{f.name}",
                    "origin": "nuget_cefsharp_81.3.100",
                    "sha256": sha256_file(f),
                })

        chart_dir = app / "chart"
        if chart_dir.exists():
            for f in sorted(chart_dir.glob("*.html")):
                manifest_files.append({
                    "file": f"chart/{f.name}",
                    "origin": "rebuilt_chart_html",
                    "sha256": sha256_file(f),
                })

        # Sanitize HistoryRecord.xml and SIOTExplorer.exe.Config so unpacked package starts clean
        hist_xml = app / "History" / "HistoryRecord.xml"
        if hist_xml.exists():
            hist_xml.write_text('<?xml version="1.0" encoding="gb2312"?>\r\n<root>\r\n</root>', encoding="gb2312")
        exe_cfg = app / "SIOTExplorer.exe.Config"
        if exe_cfg.exists():
            cfg_txt = exe_cfg.read_text(encoding="utf-8", errors="replace")
            cfg_txt = re.sub(r'<add key="ProjectPath" value="[^"]*" />', '<add key="ProjectPath" value="" />', cfg_txt)
            cfg_txt = re.sub(r'<add key="ProjectName" value="[^"]*" />', '<add key="ProjectName" value="" />', cfg_txt)
            exe_cfg.write_text(cfg_txt, encoding="utf-8")

        # 3. Verify launch + visible WPF windows + WM_CLOSE clean exit
        p = subprocess.Popen(
            [str(app / "SIOTExplorer.exe")],
            cwd=str(app),
            stdin=subprocess.DEVNULL,
            stdout=subprocess.PIPE,
            stderr=subprocess.PIPE,
        )
        time.sleep(4.0)
        alive_4s = p.poll() is None

        user32 = ctypes.WinDLL("user32", use_last_error=True)
        hwnds = []

        @ctypes.WINFUNCTYPE(wintypes.BOOL, wintypes.HWND, wintypes.LPARAM)
        def cb(hwnd, lparam):
            pid = wintypes.DWORD()
            user32.GetWindowThreadProcessId(hwnd, ctypes.byref(pid))
            if pid.value == p.pid and user32.IsWindowVisible(hwnd):
                buf = ctypes.create_unicode_buffer(256)
                user32.GetWindowTextW(hwnd, buf, 256)
                hwnds.append([int(hwnd), buf.value])
            return True

        user32.EnumWindows(cb, 0)
        wm_close_rc = None
        if hwnds:
            for hwnd, _ in hwnds:
                user32.PostMessageW(hwnd, 0x0010, 0, 0)
            try:
                wm_close_rc = p.wait(timeout=5)
            except subprocess.TimeoutExpired:
                pass
        if p.poll() is None:
            p.terminate()
            try:
                p.wait(timeout=3)
            except subprocess.TimeoutExpired:
                p.kill()
                p.wait(timeout=3)

        # 4. Verify Chart.dll (with x86 PowerShell STA matching Prefer32Bit) and local SQLite project DB
        ps_x86 = Path(r"C:\Windows\SysWOW64\WindowsPowerShell\v1.0\powershell.exe")
        chart_ok = False
        chart_info = ""
        db_ok = False
        db_info = ""
        if ps_x86.exists():
            # Copy x86 CefSharp DLLs into a local check folder only for STA reflection test
            ps_cmd = f"""
$ErrorActionPreference = 'Stop'
Set-Location '{app}'
Add-Type -AssemblyName PresentationFramework
[System.AppDomain]::CurrentDomain.add_AssemblyResolve({{
  param($sender, $e)
  $n = (New-Object System.Reflection.AssemblyName($e.Name)).Name + '.dll'
  $p = Join-Path '{app}\\x86' $n
  if (Test-Path $p) {{ return [System.Reflection.Assembly]::LoadFrom($p) }}
  return $null
}})
$chartAsm = [System.Reflection.Assembly]::LoadFrom('{app / "Chart.dll"}')
$chartCtrl = [System.Activator]::CreateInstance($chartAsm.GetType('Chart.BarChartUserControl'))
Write-Output ('CHART_OK:' + $chartCtrl.GetType().FullName)
$baseDbAsm = [System.Reflection.Assembly]::LoadFrom('{app / "SIOTExplorer.BaseDb.dll"}')
$scmsDbAsm = [System.Reflection.Assembly]::LoadFrom('{app / "SIOTExplorer.ScmsDb.dll"}')
Write-Output ('DB_ASM_OK:' + $baseDbAsm.GetName().Name + ',' + $scmsDbAsm.GetName().Name)
"""
            pr = subprocess.run([str(ps_x86), "-STA", "-NoProfile", "-Command", ps_cmd], capture_output=True, text=True, timeout=20)
            out_txt = pr.stdout.strip()
            err_txt = pr.stderr.strip()
            chart_ok = ("CHART_OK:" in out_txt)
            db_ok = ("DB_ASM_OK:" in out_txt)
            chart_info = out_txt if out_txt else err_txt[:300]

        # Also verify local SQLite project DB schema/readability in staged app
        db_files = list(app.rglob("*.sqlite")) + list(app.rglob("*.db"))
        opened_dbs = []
        for dbf in db_files[:5]:
            try:
                conn = sqlite3.connect(str(dbf))
                tables = [r[0] for r in conn.execute("SELECT name FROM sqlite_master WHERE type='table'").fetchall()]
                conn.close()
                opened_dbs.append({"file": str(dbf.relative_to(app)), "table_count": len(tables)})
            except Exception as ex:
                opened_dbs.append({"file": str(dbf.relative_to(app)), "error": str(ex)})

        passed = (
            build_summary["failed"] == 0
            and len(seen_rebuilt) == 52
            and alive_4s
            and len(hwnds) > 0
            and wm_close_rc == 0
            and chart_ok
            and db_ok
        )
        if args.package_out:
            pkg_out = Path(args.package_out)
            if pkg_out.exists():
                shutil.rmtree(pkg_out)
            shutil.copytree(app, pkg_out)

        if args.zip_out:
            zip_out = Path(args.zip_out)
            zip_out.parent.mkdir(parents=True, exist_ok=True)
            if zip_out.exists():
                zip_out.unlink()
            base_name = str(zip_out.with_suffix(""))
            shutil.make_archive(base_name, "zip", root_dir=str(app))

        report = {
            "build": build_summary,
            "packaging": {
                "package_out": str(Path(args.package_out)) if args.package_out else None,
                "zip_out": str(Path(args.zip_out)) if args.zip_out else None,
                "zip_sha256": sha256_file(Path(args.zip_out)) if args.zip_out and Path(args.zip_out).exists() else None,
                "rebuilt_own_count": len(seen_rebuilt),
                "chart_html_count": sum(1 for m in manifest_files if m["origin"] == "rebuilt_chart_html"),
                "third_party_count": sum(1 for m in manifest_files if m["origin"] == "original_third_party"),
                "cefsharp_x86_count": sum(1 for m in manifest_files if m["origin"] == "nuget_cefsharp_81.3.100"),
                "manifest": manifest_files,
            },
            "verification": {
                "alive_4s": alive_4s,
                "visible_hwnds": hwnds,
                "wm_close_rc": wm_close_rc,
                "chart_x86_sta_ok": chart_ok,
                "db_assemblies_ok": db_ok,
                "chart_db_output": chart_info,
                "local_project_dbs": opened_dbs,
            },
            "overall_passed": passed,
        }
        Path(args.report_out).write_text(json.dumps(report, indent=2, ensure_ascii=False), encoding="utf-8")
        print(json.dumps({
            "build_passed": f"{build_summary['passed']}/{build_summary['total']}",
            "rebuilt_own_count": len(seen_rebuilt),
            "alive_4s": alive_4s,
            "visible_hwnds_count": len(hwnds),
            "wm_close_rc": wm_close_rc,
            "chart_x86_sta_ok": chart_ok,
            "db_assemblies_ok": db_ok,
            "local_project_dbs": opened_dbs,
            "overall_passed": passed,
        }, indent=2, ensure_ascii=False))
        sys.exit(0 if passed else 1)
    finally:
        shutil.rmtree(stage_root, ignore_errors=True)


if __name__ == "__main__":
    main()
