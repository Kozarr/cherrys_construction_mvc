# 01-prerequisites: Verify .NET 10 tooling and preserve the existing worktree

The .NET 10 SDK is installed and the solution has no `global.json` requiring adjustment. The user created and selected a dedicated upgrade branch. Preserve all pre-existing TinyMCE changes under `wwwroot\lib\tinymce`; do not revert, stage, or commit them. Review package behavior before any operation that could replace those files.

**Done when**: The project and solution scope are confirmed, the .NET 10 SDK is available, and existing uncommitted TinyMCE changes remain untouched.
