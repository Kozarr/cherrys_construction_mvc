# Confirmed Upgrade Parameters

- **Scope:** Entire solution: `D:\repos\mvc\cherrys_construction_mvc\cherrys_construction_mvc.sln` (one web project)
- **Source framework:** .NET 7 (`net7.0`)
- **Target framework:** .NET 10 LTS (`net10.0`)
- **Flow mode:** Automatic end-to-end through assessment, planning, and execution.
- **Source control:** User approved creating and using branch `appmod/dotnet-migration--net-7-to--net-10-20261202144105`.
- **Existing worktree changes:** Preserve the pre-existing TinyMCE asset modifications; do not revert, stage, or commit them.
- **Commit strategy:** Do not create commits unless separately requested.
- **Security fixes:** Upgrade approved vulnerable packages; user deferred AutoMapper and TinyMCE pending license decisions, so leave both versions unchanged and report their remaining advisories.

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Compatibility
- Unsupported API Handling: Fix Inline

## Strategy
**Selected**: All-at-Once
**Rationale**: The solution contains one SDK-style ASP.NET Core project with no project-reference graph; a single atomic framework/package/API update is the direct approach.

### Execution Constraints
- Upgrade the single project atomically from `net7.0` to `net10.0`.
- Update compatible ASP.NET Core, EF Core, CodeGeneration, Newtonsoft.Json, MimeKit, and ImageSharp packages to the confirmed versions. Do not update AutoMapper or TinyMCE; the user deferred both licensing-dependent upgrades.
- Fix breaking API changes inline without introducing stubs.
- Preserve the existing uncommitted TinyMCE asset edits; exclude the package's build-time asset copy. Do not stage or commit any changes.
- Validate with a full solution build and available tests; report the two remaining security advisories; no commit is authorized.
