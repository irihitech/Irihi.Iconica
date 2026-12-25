"""Resolve a package release tag to a project and an immutable source commit."""

import os
import re
import subprocess
import sys
import xml.etree.ElementTree as ET

PACKAGES = {
    "core": "Core",
    "iconpark": "IconPark",
    "semi": "Semi",
    "semi-lab": "Semi.Lab",
    "lucide": "Lucide",
    "tdesign": "TDesign",
}


def git(*args, check=True):
    return subprocess.run(
        ["git", *args], check=check, capture_output=True, text=True
    )


def resolve(tag, fallback):
    match = re.fullmatch(
        r"([a-z-]+)/v([0-9]+\.[0-9]+\.[0-9]+(?:-[0-9A-Za-z.-]+)?)", tag
    )
    if not match or match[1] not in PACKAGES:
        raise ValueError("Expected <package>/v<version>, for example tdesign/v1.1.0.")

    package = PACKAGES[match[1]]
    version = match[2]
    tag_commit = git(
        "rev-parse", "--verify", "--end-of-options", f"refs/tags/{tag}^{{commit}}",
        check=False,
    )
    commit = tag_commit.stdout.strip() if tag_commit.returncode == 0 else git(
        "rev-parse", "--verify", "--end-of-options", f"{fallback}^{{commit}}"
    ).stdout.strip()

    project = f"src/Irihi.Iconica.{package}/Irihi.Iconica.{package}.csproj"
    root = ET.fromstring(git("show", f"{commit}:{project}").stdout)
    project_version = root.findtext("./PropertyGroup/Version")
    if project_version != version:
        raise ValueError(
            f"{tag} does not match {project}: expected {version}, found {project_version}."
        )
    return {"tag": tag, "package": package, "version": version, "source_sha": commit}


if __name__ == "__main__":
    try:
        values = resolve(os.environ["RELEASE_TAG"], os.environ["FALLBACK_SHA"])
        with open(os.environ["GITHUB_OUTPUT"], "a", encoding="utf-8") as output:
            for key, value in values.items():
                print(f"{key}={value}", file=output)
    except (KeyError, ValueError, ET.ParseError, subprocess.CalledProcessError) as error:
        sys.exit(f"Release validation failed: {error}")
