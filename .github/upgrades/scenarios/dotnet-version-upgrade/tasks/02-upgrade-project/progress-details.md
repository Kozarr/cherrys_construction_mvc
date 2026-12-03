# Project upgrade progress

- Retargeted `cherrys_construction_mvc.csproj` from `net7.0` to `net10.0`.
- Updated Identity EF/UI and EF Core Design/SqlServer/Tools to 10.0.15; CodeGeneration to 10.0.3; MimeKit to 5.0.0; Newtonsoft.Json to 13.0.4; and SixLabors.ImageSharp to 4.1.4.
- Removed `System.Configuration.StringValidator` from `CallToActionMessage.Subject`; the existing `StringLength(140)` continues to enforce the subject length, and the unused legacy configuration import was removed.
- Excluded the TinyMCE package build target that would overwrite the user's vendored files. AutoMapper 13.0.1 and TinyMCE 6.8.3 remain unchanged at the user's explicit request because newer releases require license decisions.
- Verified package references resolve and the project builds successfully. The direct advisory check finds the upgraded MimeKit, ImageSharp, and Newtonsoft.Json versions outside the reported affected ranges; AutoMapper and TinyMCE advisories remain due to the deferral.
- The final build succeeded (1/1 projects). No tests were found. After build, all 177 TinyMCE worktree edits remained unstaged, and the vendored entry point still reports version 6.8.3.
- No commits were created.
