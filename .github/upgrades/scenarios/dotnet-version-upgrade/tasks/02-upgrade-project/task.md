# 02-upgrade-project: Retarget the MVC project and update approved packages

Retarget the single web project from `net7.0` to `net10.0`. Align the ASP.NET Core Identity and Entity Framework Core package family to .NET 10, plus the code-generation design package and Newtonsoft.Json. Update MimeKit (4.4.0 to 5.0.0) and SixLabors.ImageSharp (3.1.3 to 4.1.4) to address their advisories. The user explicitly deferred AutoMapper and TinyMCE upgrades because they require license decisions; keep AutoMapper 13.0.1 and TinyMCE 6.8.3 unchanged, and report these remaining vulnerabilities. Preserve the existing uncommitted TinyMCE assets.

The assessment identifies source-incompatible APIs in `Program.cs`, `Data\ApplicationDbContext.cs`, and `Models\CallToActionMessage.cs`, a binary-incompatible AutoMapper registration, and changed exception-handler behavior. Inspect actual source and update only what is needed to compile and preserve intended authentication, database, error-handling, email/image, mapping, and MVC behavior. The `StringValidator` usage is redundant with `StringLength` and its `System.Configuration` import is otherwise unused. The current TinyMCE package's `CopyScriptsToProject` target copies its assets into `wwwroot\lib\tinymce` before builds; exclude that build asset so the existing 177 user changes cannot be overwritten.

## Confirmed repository findings before edits

- `cherrys_construction_mvc\cherrys_construction_mvc.csproj` is SDK-style, targets `net7.0`, contains 13 direct package references, and has no central package management.
- `Program.cs` uses `AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies())`; `ApplicationDbContext` derives from non-generic `IdentityDbContext`; `CallToActionMessage.Subject` has `StringLength(140)` and a `System.Configuration.StringValidator` attribute.
- Supported-version checks confirm .NET 10-compatible targets: Identity/EF Core 10.0.15, CodeGeneration 10.0.3, Newtonsoft.Json 13.0.4, MimeKit 5.0.0, and ImageSharp 4.1.4.
- CVE data confirms AutoMapper 13.0.1, MimeKit 4.4.0, ImageSharp 3.1.3, and TinyMCE 6.8.3 are affected. AutoMapper 15+ requires a license; TinyMCE 8 requires a license choice and may disable self-hosted use without it. The user deferred both upgrades.
- 177 pre-existing worktree edits are present under `cherrys_construction_mvc\wwwroot\lib\tinymce`; no task/build step may overwrite, revert, stage, or commit them.

**Done when**: The project targets `net10.0`; approved package updates restore without conflicts; affected source/API changes build; the TinyMCE worktree remains intact; and AutoMapper/TinyMCE advisory deferrals are clearly reported.
