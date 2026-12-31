"""Check document freshness and merge a host-agent Graphify semantic fragment."""

import argparse
import hashlib
import json
from pathlib import Path

from graphify.build import build_merge
from graphify.cluster import cluster
from graphify.export import to_json


ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "graphify-out"
SNAPSHOT = OUT / "project-documents.json"
FRAGMENT = OUT / ".graphify-project-docs.json"


def documents():
    paths = [ROOT / "TASKS.md", *sorted((ROOT / "docs").glob("*.md"))]
    return {p.relative_to(ROOT).as_posix(): p for p in paths
            if p.is_file() and p.name != "Graphify-Guide.md"}


def hashes(files):
    return {name: hashlib.sha256(path.read_bytes()).hexdigest() for name, path in files.items()}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--import-fragment", action="store_true",
                        help="merge a freshly extracted fragment and record its document hashes")
    args = parser.parse_args()
    files = documents()
    current = hashes(files)
    previous = json.loads(SNAPSHOT.read_text(encoding="utf-8")) if SNAPSHOT.exists() else {}
    graph_path = OUT / "graph.json"
    graph_data = json.loads(graph_path.read_text(encoding="utf-8")) if graph_path.exists() else {}
    indexed = {node.get("source_file") for node in graph_data.get("nodes", [])
               if node.get("_origin") == "semantic"}
    changed = sorted(name for name in current
                     if current[name] != previous.get(name) or name not in indexed)
    removed = sorted(set(previous) - set(current))
    if not args.import_fragment:
        if changed or removed:
            print("Document graph refresh required:", *changed, *removed, sep="\n  ")
            return 1
        print(f"Document graph is current ({len(current)} files).")
        return 0

    if not graph_path.exists():
        raise FileNotFoundError("Build the code graph before importing document nodes.")
    fragment = json.loads(FRAGMENT.read_text(encoding="utf-8"))
    covered = fragment.get("coverage", {})
    if not set(changed).issubset(covered) or not set(covered).issubset(files):
        raise ValueError("Fragment must cover each changed document and only current documents.")
    for name in covered:
        path = files[name]
        with path.open(encoding="utf-8-sig") as stream:
            lines = sum(1 for _ in stream)
        if covered[name] != lines:
            raise ValueError(f"Incomplete or stale fragment coverage: {name}")
    source_names = {node["source_file"] for node in fragment["nodes"]}
    if source_names != set(covered):
        raise ValueError("Every extracted document must have at least one semantic node.")
    for item in fragment["nodes"] + fragment["edges"]:
        item["_origin"] = "semantic"
    graph = build_merge([fragment], graph_path=graph_path, root=ROOT, prune_sources=removed)
    if not to_json(graph, cluster(graph), str(graph_path), force=True):
        raise RuntimeError("Document graph write failed.")
    if hashes(files) != current:
        raise RuntimeError("Documents changed during extraction; rerun the refresh.")
    SNAPSHOT.write_text(json.dumps(current, indent=2), encoding="utf-8")
    print(f"Imported {len(fragment['nodes'])} semantic nodes from {len(covered)} documents; {len(files)} current.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
