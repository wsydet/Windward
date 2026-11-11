# Windward Terrain Studio — Miaoda migration

This is the independent website repository for Miaoda app `app_17hb7jtcyk3`.
The new Feishu account owns and publishes the application. Git commit author
configuration follows the original Windward workspace; the Unity main repository
is neither committed nor pushed by this workflow.

## Authority

Unity is the only adopted version. `client/src/pages/terrain-studio/data/unity-baseline.json`
contains the five saved and verified rooms A/B/C/D/FirstStep, snapshot
`unity-1246a005ad05c84adc7b`. It is published as code data with no writable API.
`rooms.json` retains the original frozen source bytes and fingerprints.
Other rooms may only contain initial grid calibration; they are not adopted.

Website changes are independent, unadopted public drafts. The visitor saves once,
keeps the generated draft link, and subsequent edits autosave. Exported JSON is
reviewed in conversation for explicitly selected rooms before any Unity write.
After saving and reopening Unity, the user can request a manual baseline update.
No browser storage is read, cleared or written. Original site and local backups
remain available; unknown old-site cloud draft links are not deleted or migrated
implicitly.

## Preserved editor

The existing editor implementation lives in `legacy/` and is intentionally retained
to preserve canvas behavior, rules, identity, one-way/mechanism bindings and export
format. The platform adapter uses the supported axiosForBackend, URL resolver,
logger, FileService and injected Drizzle connection. No runtime CLI or custom login
is implemented. The platform entry, ViewModule and CSRF protection are retained.

1896 original PNG files are in the app's file storage as a stored ZIP resource:
bucket `bucket_aadk5h642i2bg`, path `/1880851530943628.zip`, SHA-256
`a559fddaebfe020f19ad476c628943565e1ffd8beb5ff4737b89b4978768de76`.
The browser downloads a fresh signed URL, verifies the complete archive and file
count, and uses blob URLs for the exact image bytes. No raster assets or inline
base64 are committed to this repository.

## Storage

Public draft routes are under `/api/terrain-drafts`; the SDK supplies the platform
application prefix and CSRF token. Only draft create/read/update and the fixed asset
bundle descriptor are exposed. No list/delete/baseline mutation endpoint exists.
Drafts are public working material, not a confidential storage service. The database
allows public draft access, while visitors have no DELETE policy. The payload is
never promoted to Unity automatically. An integer version and conditional UPDATE
implement ETag optimistic concurrency: stale writes return 412.

`BODY_SIZE_LIMIT` is set for dev and online to support the existing multi-room JSON.
DDL was applied through lark-cli and `schema.ts` generated using the official tool.
The initial restrictive policy was corrected after a real API request exposed that
the supported runtime connection uses `dataloom_user` rather than the assumed role
membership. No production runtime DDL is executed.

## Validation

Type checks, server/client production build and the complete pre-commit checks pass.
Real local API calls returned POST 201, GET 200, conditional PUT 200, stale PUT 412,
malformed UUID 400 and nonexistent baseline write route 404. A browser downloaded
and verified the real asset bundle, loaded the five-room baseline and saved the
complete editor draft to the real development database. Windows SDK log rotation
subsequently encountered EBUSY during local preview; hosted anonymous access and
roundtrip must be recorded separately after publication.

The two pre-commit launch scripts were made Windows-compatible by invoking npm/npx
through their Node entrypoints, retaining exact argv and all original checks.
Hooks were not disabled. Original scripts remain unchanged on non-Windows hosts.
