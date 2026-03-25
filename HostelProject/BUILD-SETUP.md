# Building this WebForms project

## 1. Visual Studio / MSBuild (required)

The project imports `Microsoft.WebApplication.targets`. Install **one** of:

- **Visual Studio** with workload **ASP.NET and web development**, or  
- **Build Tools for Visual Studio** with **ASP.NET and web development build tools**

Also install **.NET Framework 4.8 Developer Pack** (targeting pack).

Without this, you get: `MSB4019` … `Microsoft.WebApplication.targets` was not found.

## 2. NuGet restore

Restore packages (in Visual Studio: right-click solution → **Restore NuGet Packages**, or use Package Manager Console):

- **`CkeditorForASP.NET` (3.6.4)** — `CKEditor.NET.dll` is referenced from  
  `..\packages\CkeditorForASP.NET.3.6.4\lib\net40\CKEditor.NET.dll`  
  (if that path is missing after restore, check `lib\net35\` or `lib\net20\` inside the same package folder and fix the `<HintPath>` in `HostelProject.csproj`).

**Ajax Control Toolkit:** the master page uses the built-in **`<asp:ScriptManager>`** (not `ToolkitScriptManager`), so you do **not** need the AjaxControlToolkit package for this project unless you add extender controls later.

### CKEditor compile errors (`CKEditor` / `CKEditor.NET`)

The designers use an **extern alias** (`CKEditorAsm`) so the nested namespace `CKEditor.NET` resolves correctly.

If you still get missing-assembly errors, ensure **`CKEditor.NET.dll`** exists in one of these locations (the `.csproj` picks the first that exists):

- `packages\CkeditorForASP.NET.3.6.4\lib\net40\CKEditor.NET.dll`
- `packages\CkeditorForASP.NET.3.6.4\lib\net35\CKEditor.NET.dll`
- `packages\CkeditorForASP.NET.3.6.4\lib\CKEditor.NET.dll`
- `HostelProject\lib\CKEditor.NET.dll` (manual copy — see `lib\README-CKEditor.txt`)

## 3. Designer files (`*.aspx.designer.cs`) and Solution Explorer nesting

**Designer code never lives inside the `.aspx` file** — the `.aspx` file is markup only.  
Visual Studio shows `Page.aspx.designer.cs` **nested under** `Page.aspx` when the `.csproj` has:

```xml
<Compile Include="Page.aspx.designer.cs">
  <DependentUpon>Page.aspx</DependentUpon>
</Compile>
```

This project includes those entries (added after regenerating designers).

To **regenerate** control fields from markup and **re-link** nesting in the project file:

```powershell
cd HostelProject
powershell -ExecutionPolicy Bypass -File tools\Generate-Designers.ps1
powershell -ExecutionPolicy Bypass -File tools\Patch-Csproj-DesignerNested.ps1
```

(`Patch-Csproj-DesignerNested.ps1` skips if designer entries are already present.)
