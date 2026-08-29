# Package Manifest

## Included

- WENNY Unity project source: `Assets/`, `Packages/`, and `ProjectSettings/`.
- WENNY Python backend source and analysis utilities.
- MOCHI_DUAL Unity project source: `Assets/`, `Packages/`, and `ProjectSettings/`.
- MOCHI_DUAL Python backend, multi-person aggregator, analysis utilities, and tests.
- Architecture and function-to-file documentation.
- Available MOCHI_DUAL_001 evidence copied from the research workspace.

## Git LFS

All `*.fbx` files are tracked through Git LFS. This includes the two required
`apple.fbx` assets of 102,294,572 bytes each. The broad FBX rule avoids a future
ordinary-Git commit if another binary model grows beyond the hosting limit.

Large PNG files remain ordinary Git files because none exceeds 50 MB; the
largest is 45,878,630 bytes. No `.onnx`, `.pt`, `.pth`, or `.engine` model
weights were found in the package.

## Excluded

The following ten source ZIP archives and their Unity `.meta` sidecars are
excluded by path-specific `.gitignore` rules:

- Four `Desktop_Computer_LagzDesign/*.zip` archives in the WENNY tree.
- Four matching archives in the MOCHI_DUAL tree.
- `ORANGE JUICE.zip` in each Unity tree.

Reason: Unity runtime/scene assets contain no non-meta reference to any ZIP
GUID, while extracted FBX/GLB/material/texture assets are already included.
The archives remain untouched in the original source projects and package
working directory; they are merely excluded from future Git staging.

## Excluded runtime/cache data

Unity `Library`, `Temp`, `Logs`, `obj`, `UserSettings`, `MemoryCaptures`, and
build outputs are not packaged. Python caches, virtual environments, runtime
logs, debug images, and secrets are also excluded.
