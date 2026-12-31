"""Compare actual retrieval payloads on fixed navigation questions, not model billing."""

import json
import os
from pathlib import Path
import re
import subprocess
import time

import tiktoken


ROOT = Path(__file__).resolve().parents[1]
GRAPHIFY = ROOT / ".graphify-tools/venv/Scripts/graphify.exe"
ENCODING = tiktoken.get_encoding("o200k_base")
CASES = [
    ("create_booking", ["CreateBooking"],
     ["FrmBooking.cs", "BookingService.cs", "BookingRepository.cs"]),
    ("available_rooms", ["GetAvailableRoomsByDateRange", "GetAvailableRooms"],
     ["FrmBooking.cs", "RoomService.cs", "RoomRepository.cs", "BookingService.cs"]),
    ("cancel_booking", ["CancelBooking", "CancelAndReleaseRooms"],
     ["BookingsControl.cs", "BookingService.cs", "BookingRepository.cs"]),
    ("login", ["Login", "GetByUsername", "UserSession"],
     ["LoginForm.cs", "AuthService.cs", "UserRepository.cs", "UserSession.cs"]),
    ("customer_history", ["GetCustomerBookingHistory", "GetByCustomerId"],
     ["FrmCustomerBookingHistory.cs", "CustomerService.cs", "BookingRepository.cs"]),
]


def run(args):
    started = time.perf_counter()
    result = subprocess.run(args, cwd=ROOT, capture_output=True, text=True,
                            encoding="utf-8", errors="replace",
                            env={**os.environ, "PYTHONUTF8": "1"})
    output = result.stdout + result.stderr
    return output, {
        "tokens": len(ENCODING.encode(output)),
        "seconds": round(time.perf_counter() - started, 3),
        "exit_code": result.returncode,
    }


def coverage(output, expected):
    matches = set(re.findall(r"(?<![\w.])([\w.]+\.cs)(?=[:\s\]\"'])", output))
    hits = sorted(matches.intersection(expected))
    return {"hits": hits, "recall": round(len(hits) / len(expected), 3),
            "precision": round(len(hits) / len(matches), 3) if matches else 0,
            "matched_files": sorted(matches)}


def main():
    output_dir = ROOT / "graphify-out/benchmark"
    output_dir.mkdir(parents=True, exist_ok=True)
    results = []
    for name, symbols, expected in CASES:
        pattern = r"\b(?:" + "|".join(map(re.escape, symbols)) + r")\b"
        rg = ["rg", "-n", "--no-heading", "--color", "never", "-g", "*.cs",
              "-g", "!*.Designer.cs", pattern, "src", "tests"]
        raw, raw_metrics = run(rg)
        contextual, context_metrics = run(rg[:1] + ["-C", "2"] + rg[1:])
        graph, graph_metrics = run([str(GRAPHIFY), "query", " ".join(symbols),
                                    "--budget", "1000", "--depth", "2"])
        graph_metrics.update(coverage(graph, expected))
        raw_metrics.update(coverage(raw, expected))
        context_metrics.update(coverage(contextual, expected))
        fallback = graph_metrics["recall"] < 1 or graph_metrics["exit_code"] != 0
        combined = graph + (raw if fallback else "")
        graph_with_fallback = {"tokens": len(ENCODING.encode(combined)),
                               "seconds": round(graph_metrics["seconds"] +
                                                (raw_metrics["seconds"] if fallback else 0), 3),
                               "fallback": fallback, **coverage(combined, expected)}
        paths = [p for p in (ROOT / "src").rglob("*.cs") if p.name in expected]
        whole_files = sum(len(ENCODING.encode(p.read_text(encoding="utf-8-sig"))) for p in paths)
        for label, text in [("rg", raw), ("rg-context", contextual), ("graph", graph)]:
            (output_dir / f"{name}-{label}.txt").write_text(text, encoding="utf-8")
        results.append({"case": name, "symbols": symbols, "expected_files": expected,
                        "rg": raw_metrics, "rg_context": context_metrics,
                        "graph": graph_metrics, "graph_with_fallback": graph_with_fallback,
                        "whole_expected_files_tokens": whole_files})
    report = {"encoding": "o200k_base", "cases": results,
              "totals": {key: sum(case[key]["tokens"] for case in results)
                         for key in ("rg", "rg_context", "graph", "graph_with_fallback")},
              "whole_expected_files_tokens": sum(c["whole_expected_files_tokens"] for c in results)}
    (output_dir / "results.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
    for case in results:
        print(f'{case["case"]}: rg={case["rg"]["tokens"]}, '
              f'rg context={case["rg_context"]["tokens"]}, '
              f'graph={case["graph"]["tokens"]}, '
              f'graph recall={case["graph"]["recall"]}, '
              f'graph+fallback={case["graph_with_fallback"]["tokens"]}, '
              f'whole files={case["whole_expected_files_tokens"]}')
    print(json.dumps(report["totals"]))
    print(f'Whole expected files: {report["whole_expected_files_tokens"]} tokens')


if __name__ == "__main__":
    main()
