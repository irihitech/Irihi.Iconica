#!/usr/bin/env python3
"""Search the bundled icon catalog without modifying it."""

import argparse
import json
from pathlib import Path
import sys

SETS = ("IconPark", "Semi", "Semi.Lab", "TDesign", "Lucide")
DEFAULT_CATALOG = Path(__file__).resolve().parents[1] / "assets" / "catalog"


def read_catalog(catalog):
    with (catalog / "packages.json").open(encoding="utf-8") as stream:
        packages = json.load(stream)
    for icon_set in SETS:
        path = catalog / f"{icon_set}.jsonl"
        with path.open(encoding="utf-8") as stream:
            for line in stream:
                icon = json.loads(line)
                icon["packageVersion"] = packages[icon["package"]]
                icon["xaml"] = f'<{icon["prefix"]}:{icon["className"]} />'
                yield icon


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("query", help="Case-insensitive name or keyword")
    parser.add_argument("--set", choices=SETS, dest="icon_set")
    parser.add_argument("--limit", type=int, default=20, help="Maximum results, 0 for all")
    parser.add_argument("--format", choices=["text", "json"], default="text")
    parser.add_argument("--catalog", type=Path, default=DEFAULT_CATALOG, help="Catalog directory")
    args = parser.parse_args()
    if args.limit < 0:
        parser.error("--limit must be nonnegative")
    try:
        catalog = list(read_catalog(args.catalog))
    except (OSError, ValueError, KeyError) as error:
        print(f"Cannot read icon catalog: {error}", file=sys.stderr)
        return 1
    query = args.query.casefold()
    matches = []
    for icon in catalog:
        if args.icon_set and icon["package"] != f"Irihi.Iconica.{args.icon_set}":
            continue
        fields = [icon[key] for key in ("className", "name", "title", "category", "categoryChinese")]
        if any(query in value.casefold() for value in fields + icon["keywords"]):
            matches.append(icon)
    matches.sort(key=lambda icon: (
        query not in (icon["className"].casefold(), icon["name"].casefold()),
        not icon["className"].casefold().startswith(query),
        icon["package"], icon["className"],
    ))
    if args.limit:
        matches = matches[:args.limit]
    if args.format == "json":
        print(json.dumps(matches, ensure_ascii=False, indent=2))
    else:
        for icon in matches:
            print(f'{icon["package"]} {icon["packageVersion"]}  {icon["xaml"]}  {icon["namespace"]}')
    return 0


if __name__ == "__main__":
    sys.exit(main())
