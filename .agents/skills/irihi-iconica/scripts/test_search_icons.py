"""Verify the catalog against the generated controls in this repository."""

import json
from pathlib import Path
import re
import runpy
import subprocess
import sys
import unittest
import xml.etree.ElementTree as ET

SCRIPT = Path(__file__).resolve().with_name("search_icons.py")
ROOT = SCRIPT.parents[4]
CATALOG = runpy.run_path(str(SCRIPT))["read_catalog"]


class SearchIconsTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.icons = list(CATALOG(SCRIPT.parents[1] / "assets" / "catalog"))

    def test_catalog_matches_generated_controls(self):
        declared = set()
        for path in (ROOT / "src").glob("Irihi.Iconica.*/Generated/**/*.cs"):
            header = path.read_text(encoding="utf-8-sig")[:1000]
            namespace = re.search(r"namespace ([\w.]+);", header)
            class_name = re.search(r"public (?:sealed )?class (\w+)", header)
            if namespace and class_name:
                declared.add(f"{namespace[1]}.{class_name[1]}")
        catalog_types = [icon["type"] for icon in self.icons]
        self.assertTrue(catalog_types)
        self.assertTrue(all(icon["packageVersion"] for icon in self.icons))
        self.assertEqual(len(catalog_types), len(set(catalog_types)))
        self.assertEqual(set(catalog_types), declared)

    def test_search_and_package_filter(self):
        result = subprocess.run(
            [sys.executable, str(SCRIPT), "search", "--set", "Lucide", "--format", "json"],
            check=True, capture_output=True, text=True,
        )
        icons = json.loads(result.stdout)
        self.assertEqual(icons[0]["type"], "Irihi.Iconica.Lucide.Icons.Search")
        self.assertEqual(icons[0]["xaml"], "<lucide:Search />")
        self.assertTrue(all(icon["package"] == "Irihi.Iconica.Lucide" for icon in icons))

    def test_package_versions_match_projects(self):
        catalog = SCRIPT.parents[1] / "assets" / "catalog"
        packages = json.loads((catalog / "packages.json").read_text(encoding="utf-8"))
        self.assertEqual(set(packages), {icon["package"] for icon in self.icons})
        for package, version in packages.items():
            project = ROOT / "src" / package / f"{package}.csproj"
            self.assertEqual(version, ET.parse(project).findtext("./PropertyGroup/Version"))
        for icon_set in CATALOG.__globals__["SETS"]:
            with (catalog / f"{icon_set}.jsonl").open(encoding="utf-8") as stream:
                self.assertNotIn("packageVersion", json.loads(next(stream)))

    def test_lab_namespace(self):
        heart = next(icon for icon in self.icons if icon["type"] == "Irihi.Iconica.Semi.Lab.Heart")
        self.assertEqual(heart["namespace"], "https://irihi.tech/iconica/semi/lab")
        self.assertEqual(heart["xaml"], "<semilabicon:Heart />")

    def test_missing_catalog_fails(self):
        result = subprocess.run(
            [sys.executable, str(SCRIPT), "search", "--catalog", str(ROOT / "missing-catalog")],
            capture_output=True, text=True,
        )
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("Cannot read icon catalog", result.stderr)


if __name__ == "__main__":
    unittest.main()
