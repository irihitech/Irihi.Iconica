# Releases

## Icon packages

Run **Release Tag** from `main` and enter a tag such as `tdesign/v1.1.0`.
The tag prefix selects one package, and the version must match its project
file at the source commit. Existing tags are built from their own commit.
For a new tag, the workflow builds the selected ref's commit and creates the
tag with the draft release. Enable **Upload to NuGet** only when ready to
publish. The release contains the package and its symbols.

Core and Semi.Lab use `core/vX.Y.Z` and `semi-lab/vX.Y.Z` respectively.
Publish Core separately when its version changes. Packages reference the
Core version declared by the source project.

## Demo

**Publish Windows Demo** builds the Windows single-file and NativeAOT variants
on demand. Download them from the workflow run's artifacts. They are not
attached to package releases. The macOS ARM64 build check is available through
manual dispatch of **CI** and produces no installer.

The browser demo deploys to GitHub Pages on relevant pushes to `main`.
**Deploy to GitHub Pages** can also be run manually.
