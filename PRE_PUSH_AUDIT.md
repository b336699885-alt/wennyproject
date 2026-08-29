# Pre-Push Audit

Package:
`/home/mochi/pros/gitlab_packages/wenny_mochi_multiperson`

GitLab:
`git@gitlab.com:shiuan93121/wenny-mochi-multiperson.git`

WENNY:
READY

MOCHI_DUAL:
READY

MOCHI_DUAL_001:
INCOMPLETE — `experiments/MOCHI_DUAL_001/` exists but contains no evidence files.

Architecture docs:
INCOMPLETE — `WENNY_ARCHITECTURE.md`, `MOCHI_DUAL_ARCHITECTURE.md`, and `WENNY_VS_MOCHI_DUAL.md` are missing. `FUNCTION_TO_FILE_MAP.md` is present.

Function-to-file map:
READY

## Security findings

| File | Type | Risk | Action |
|---|---|---|---|
| `wenny/unity/ProjectSettings/ProjectSettings.asset` | Unity certificate-password field name | Low | Field-name match reviewed; no credential file or private-key signature found. Keep under review during staged scan. |
| `mochi_dual/unity/ProjectSettings/ProjectSettings.asset` | Unity certificate-password field name | Low | Field-name match reviewed; no credential file or private-key signature found. Keep under review during staged scan. |
| Two copies of third-party `SpineProxy.cs` | Third-party author/contact metadata | Low | Not an account credential. Review licensing/attribution before publication. |

Secrets found:
0 confirmed secrets

Unsafe credentials:
NO

Private-key signatures:
0

Non-local authenticated MongoDB URIs:
0

## Large-file findings

Large files (>20 MB):
10

Files over 100,000,000 bytes:
2

Largest files:

- `wenny/unity/Assets/object_models/apple/source/apple.fbx` — 102,294,572 bytes
- `mochi_dual/unity/Assets/object_models/apple/source/apple.fbx` — 102,294,572 bytes
- Two copies of `apple_u1_v1_diffuse_2.png` — 45,878,630 bytes each
- Two copies of `apple_u1_v1_normal.png` — 33,505,253 bytes each
- Four egg texture files — approximately 21.8 MB each

Additional archives requiring review include duplicated Unity source texture ZIP files (approximately 18.8 MB and 18.2 MB each).

Git LFS required:
YES — the two 102.3 MB FBX files must not be added as ordinary Git blobs. Git LFS is not currently available in PATH.

Unity cache excluded:
YES

Python cache excluded:
YES

Git identity:
NOT CONFIGURED (global `user.name` and `user.email` are empty)

Ubuntu GitLab SSH:
NOT TESTED — audit stopped at the large-file safety gate.

Remote project:
NOT TESTED — audit stopped at the large-file safety gate.

Ready to push:
NO

## Required decision

Choose whether to:

1. install/configure Git LFS and track required Unity binary assets; or
2. exclude selected oversized/duplicated source assets after confirming they are not needed to reconstruct the Unity projects.

No Git repository was initialized, staged, committed, or pushed during this audit.
