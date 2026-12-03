# .NET 10 LTS Upgrade Plan

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | The solution is a single SDK-style application with no project-reference graph. |
| Unsupported API Handling | Fix Inline | The assessment reports one binary-incompatible API and nine source-incompatible API findings in this project. |

### Selected Strategy
**All-At-Once** — Upgrade the sole project simultaneously in a single operation.
**Rationale**: One SDK-style web application, no project dependency graph, and .NET 10 is the selected supported LTS target.

## Project

- `cherrys_construction_mvc\cherrys_construction_mvc.csproj` — ASP.NET Core MVC application, currently `net7.0`, target `net10.0`.

### 01-prerequisites: Verify .NET 10 tooling and preserve the existing worktree

The .NET 10 SDK is installed and the solution has no `global.json` requiring adjustment. The user created and selected a dedicated upgrade branch. Preserve all pre-existing TinyMCE changes under `wwwroot\lib\tinymce`; do not revert, stage, or commit them. Review package behavior before any operation that could replace those files.

**Done when**: The project and solution scope are confirmed, the .NET 10 SDK is available, and existing uncommitted TinyMCE changes remain untouched.

### 02-upgrade-project: Retarget the MVC project and update approved packages

Retarget the single web project from `net7.0` to `net10.0`. Align ASP.NET Core Identity and Entity Framework Core to 10.0.15, CodeGeneration to 10.0.3, Newtonsoft.Json to 13.0.4, MimeKit to 5.0.0, and ImageSharp to 4.1.4. The user explicitly deferred AutoMapper and TinyMCE upgrades because they require licensing decisions; keep versions 13.0.1 and 6.8.3 unchanged and report their remaining advisories. The current TinyMCE package build target overwrites `wwwroot\lib\tinymce`; exclude its build assets to preserve the existing user edits.

The assessment identifies compatibility findings in `Program.cs`, `Data\ApplicationDbContext.cs`, and `Models\CallToActionMessage.cs`. The project builds with the updated framework/package family; remove the redundant `System.Configuration.StringValidator` attribute because the model already enforces the 140-character limit with `StringLength`. The exception handler remains routed to the existing `/User/Home/Error` endpoint. Preserve authentication, database, error-handling, email/image, mapping, and MVC behavior.

**Done when**: The project targets `net10.0`; approved package updates restore without conflicts; affected source compiles; TinyMCE edits remain intact and unstaged; and the two explicitly deferred security advisories are reported.

### 03-final-validation: Build and verify the upgraded solution

Build the project, discover and run available tests, and re-check advisory status for direct dependencies. Verify the TinyMCE user worktree remains at 177 unstaged edits and no staged files. Do not create a commit.

**Done when**: The project builds successfully, available tests pass (or no test project is present), the approved package advisories are resolved, the deferred AutoMapper/TinyMCE advisories are documented, and all pre-existing TinyMCE edits remain intact.
