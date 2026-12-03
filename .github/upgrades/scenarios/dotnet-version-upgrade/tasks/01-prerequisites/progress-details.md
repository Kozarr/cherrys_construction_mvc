# Prerequisite verification

- Confirmed the active solution is `cherrys_construction_mvc.sln`, containing the single SDK-style MVC project.
- Confirmed .NET 10 SDK availability and no `global.json` requiring a change.
- Confirmed branch `appmod/dotnet-migration--net-7-to--net-10-20261202144105` is active.
- Captured the pre-existing TinyMCE worktree scope: 177 unstaged file changes, none staged.
- Inspected the TinyMCE 6.8.3 NuGet build target; it copies package scripts into `wwwroot\lib\tinymce` before builds. The project reference now excludes build assets to prevent overwriting those existing changes.
