# Pre-Push Audit V2

## Target

- Package: `/home/mochi/pros/gitlab_packages/wenny_mochi_multiperson`
- GitLab SSH URL: `git@gitlab.com:shiuan93121/wenny-mochi-multiperson.git`
- Expected namespace: `shiuan93121`
- Expected visibility: `PRIVATE`

## Preparation status

| Check | Status | Evidence |
|---|---|---|
| Git LFS | READY | `git-lfs/3.7.1`; global LFS filter installed; package `.gitattributes` contains `*.fbx filter=lfs diff=lfs merge=lfs -text` |
| Git identity | READY | `user.name=謝家軒`; `user.email=shiuan93121@gmail.com` |
| Ubuntu GitLab SSH | PASS | `ssh -T git@gitlab.com` returned `Welcome to GitLab, @shiuan93121!` |
| WENNY | READY | Unity `Assets/Packages/ProjectSettings` and backend `app.py` present |
| MOCHI_DUAL | READY | Unity/backend present; `modules/multi_person/` present |
| MOCHI_DUAL_001 | READY | Raw individual CSV, scene JSONL, metrics, manifests and command history copied and checked |
| Architecture docs | READY | All three requested architecture documents present |
| Function-to-file map | READY | `docs/architecture/FUNCTION_TO_FILE_MAP.md` present |

## Git LFS and large files

- Files larger than 20 MB: **10**.
- Large files requiring LFS: **2**.
- LFS-tracked large files:
  - `wenny/unity/Assets/object_models/apple/source/apple.fbx` — 102,294,572 bytes.
  - `mochi_dual/unity/Assets/object_models/apple/source/apple.fbx` — 102,294,572 bytes.
- The `*.fbx` rule covers **312 FBX files** in the current package, preventing
  future FBX growth from becoming an ordinary Git blob.
- Remaining large files are PNG assets between 21.8 MB and 45.9 MB. None
  exceeds the 50 MB LFS recommendation threshold selected for this package.
- No `.onnx`, `.pt`, `.pth`, or `.engine` model weights are present.

The `.gitattributes` rule was written directly because this preparation round
explicitly prohibits `git init`; `git lfs track` requires a Git work tree.
After initialization, staged attributes must be verified before commit.

## Excluded source archives

- Source ZIP archives excluded: **10**.
- Their ten Unity `.zip.meta` sidecars are also excluded so the Git tree will
  not contain dangling metadata.
- Source inspection found zero non-meta GUID references to these archives.
- Extracted FBX/GLB/material/texture assets are retained.
- The archive files remain in the package working directory and all original
  source projects; only future Git staging is excluded.

See `PACKAGE_MANIFEST.md` and the path-specific `.gitignore` rules.

## MOCHI_DUAL_001 evidence

Copied without changing the source evidence:

- `metrics/METRICS.json`
- `metrics/INDIVIDUAL_PREDICTIONS.csv`
- `logs/SCENE_AGGREGATION.jsonl`
- `logs/COMMAND_HISTORY.md`
- `manifests/MANIFEST.json`
- `manifests/MANIFEST.md`
- `manifests/FILES_CHANGED.md`
- `manifests/CODE_MAP.md`

Independent recomputation from copied raw evidence:

| Metric | Recomputed result |
|---|---:|
| Mom HAR | 51 / 56 = 91.07142857% |
| Dad HAR | 54 / 56 = 96.42857143% |
| Combined HAR | 105 / 112 = 93.75% |
| Unique paired scenes | 35 |
| Scene pairing | 35 / 35 = 100% |
| Whole-scene exact match | 32 / 35 = 91.42857143% |
| Backfilled/facing-unavailable scenes | 8 / 35 |

The evidence README records the BPA observation limitation, unavailable
identity ground truth, and rule-based meaning of `joint_state`.

## Documentation

Architecture docs: **READY**

- `docs/architecture/WENNY_ARCHITECTURE.md`
- `docs/architecture/MOCHI_DUAL_ARCHITECTURE.md`
- `docs/architecture/WENNY_VS_MOCHI_DUAL.md`
- `docs/architecture/FUNCTION_TO_FILE_MAP.md`

The documents distinguish Unity-avatar skeleton features from RGB pose
estimation and individual HAR from downstream multi-person aggregation.

## Security scan

- Confirmed secrets: **0**.
- Unsafe credentials: **NO**.
- `.env` files: **0**.
- Private-key files/signatures inside package: **0**.
- Authenticated/non-local MongoDB URIs: **0**.
- Unity cache directories: **0**.
- Python cache/virtual-environment/debug-image directories: **0**.
- Runtime `.log` files: **0**.

Two Unity `ProjectSettings.asset` files contain the standard
`metroCertificatePassword` field name. This was reviewed as a field-name match,
not a credential file or confirmed secret. Third-party source attribution is
not classified as account credential data.

## SSH and remote project

- GitLab ED25519 host fingerprint was checked against GitLab.com's published
  instance fingerprints before first connection.
- Ubuntu SSH account: **PASS — `@shiuan93121`**.
- `git ls-remote git@gitlab.com:shiuan93121/wenny-mochi-multiperson.git`:
  **REMOTE NOT FOUND OR NOT YET AUTHORIZED**.

Because SSH authentication succeeded as the expected account, the most likely
remaining condition is that the target project has not yet been created.
Create a **Private blank project** named `wenny-mochi-multiperson` under
`shiuan93121`, without initializing it with a README.

## Gate decision

- Large files: LFS RULE READY.
- Secrets: CLEAN.
- Package content: READY.
- Ready to initialize Git: **YES**.
- Ready to push: **NO — target Private GitLab project must first exist and its
  visibility must be confirmed**.

No `git init`, `git add`, `git commit`, or `git push` was executed in this
preparation round.
