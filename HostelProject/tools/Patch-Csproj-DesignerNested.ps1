# Adds <Compile Include="*.aspx.designer.cs"><DependentUpon>*.aspx</DependentUpon></Compile>
# after WelcomeMsg.aspx.cs block in HostelProject.csproj (for VS nesting under .aspx).
$ErrorActionPreference = "Stop"
$hostelDir = Split-Path -Parent $PSScriptRoot
$csprojPath = Join-Path $hostelDir "HostelProject.csproj"
$lines = New-Object System.Collections.Generic.List[string]
Get-ChildItem -Path $hostelDir -Filter "*.aspx.designer.cs" -File | Sort-Object Name | ForEach-Object {
    $aspx = $_.Name -replace "\.aspx\.designer\.cs$", ".aspx"
    [void]$lines.Add('    <Compile Include="' + $_.Name + '">')
    [void]$lines.Add("      <DependentUpon>$aspx</DependentUpon>")
    [void]$lines.Add("    </Compile>")
}
$block = ($lines -join [Environment]::NewLine) + [Environment]::NewLine
$raw = [System.IO.File]::ReadAllText($csprojPath)
if ($raw -match 'ACBill\.aspx\.designer\.cs') {
    Write-Host "Designer Compile entries already present - skipping."
    exit 0
}
$needle = @'
    <Compile Include="WelcomeMsg.aspx.cs">
      <DependentUpon>WelcomeMsg.aspx</DependentUpon>
      <SubType>ASPXCodeBehind</SubType>
    </Compile>
'@
if (-not $raw.Contains($needle)) {
    Write-Error "WelcomeMsg.aspx.cs block not found exactly as expected."
}
$suffix = [Environment]::NewLine + $block
$newRaw = $raw.Replace($needle, $needle + $suffix)
[System.IO.File]::WriteAllText($csprojPath, $newRaw, [System.Text.UTF8Encoding]::new($false))
$n = [int]($lines.Count / 3)
Write-Host "Patched: inserted $n designer Compile entries after WelcomeMsg.aspx.cs"
