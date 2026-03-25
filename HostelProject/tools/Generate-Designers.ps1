# Generates *.aspx.designer.cs and AdminMaster.master.designer.cs from markup.
# Run from repo root: pwsh -File HostelProject/tools/Generate-Designers.ps1

$ErrorActionPreference = "Stop"
$projectRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$hostelDir = Join-Path $projectRoot "HostelProject"

function Get-FullTypeName {
    param([string]$prefix, [string]$tag)
    # AjaxControlToolkit uses TagPrefix "asp" for some controls
    $ajax = @{
        "ToolkitScriptManager" = "global::AjaxControlToolkit.ToolkitScriptManager"
    }
    if ($ajax.ContainsKey($tag)) { return $ajax[$tag] }

    if ($prefix -eq "CKEditor" -and $tag -eq "CKEditorControl") {
        # Do not use global:: here — global::CKEditor.NET breaks parsing (CKEditor looked up as a root namespace).
        return "CKEditor.NET.CKEditorControl"
    }

    $std = @{
        "TextBox" = "global::System.Web.UI.WebControls.TextBox"
        "Button" = "global::System.Web.UI.WebControls.Button"
        "LinkButton" = "global::System.Web.UI.WebControls.LinkButton"
        "ImageButton" = "global::System.Web.UI.WebControls.ImageButton"
        "DropDownList" = "global::System.Web.UI.WebControls.DropDownList"
        "ListBox" = "global::System.Web.UI.WebControls.ListBox"
        "GridView" = "global::System.Web.UI.WebControls.GridView"
        "Label" = "global::System.Web.UI.WebControls.Label"
        "HiddenField" = "global::System.Web.UI.WebControls.HiddenField"
        "CheckBox" = "global::System.Web.UI.WebControls.CheckBox"
        "RadioButton" = "global::System.Web.UI.WebControls.RadioButton"
        "RadioButtonList" = "global::System.Web.UI.WebControls.RadioButtonList"
        "CheckBoxList" = "global::System.Web.UI.WebControls.CheckBoxList"
        "FileUpload" = "global::System.Web.UI.WebControls.FileUpload"
        "Image" = "global::System.Web.UI.WebControls.Image"
        "HyperLink" = "global::System.Web.UI.WebControls.HyperLink"
        "Literal" = "global::System.Web.UI.WebControls.Literal"
        "Panel" = "global::System.Web.UI.WebControls.Panel"
        "PlaceHolder" = "global::System.Web.UI.WebControls.PlaceHolder"
        "Repeater" = "global::System.Web.UI.WebControls.Repeater"
        "DataList" = "global::System.Web.UI.WebControls.DataList"
        "DetailsView" = "global::System.Web.UI.WebControls.DetailsView"
        "FormView" = "global::System.Web.UI.WebControls.FormView"
        "RequiredFieldValidator" = "global::System.Web.UI.WebControls.RequiredFieldValidator"
        "RegularExpressionValidator" = "global::System.Web.UI.WebControls.RegularExpressionValidator"
        "CompareValidator" = "global::System.Web.UI.WebControls.CompareValidator"
        "RangeValidator" = "global::System.Web.UI.WebControls.RangeValidator"
        "CustomValidator" = "global::System.Web.UI.WebControls.CustomValidator"
        "ValidationSummary" = "global::System.Web.UI.WebControls.ValidationSummary"
        "UpdatePanel" = "global::System.Web.UI.UpdatePanel"
        "ScriptManager" = "global::System.Web.UI.ScriptManager"
        "Timer" = "global::System.Web.UI.Timer"
        "ContentPlaceHolder" = "global::System.Web.UI.WebControls.ContentPlaceHolder"
        "Content" = "global::System.Web.UI.WebControls.Content"
    }
    if ($std.ContainsKey($tag)) { return $std[$tag] }

    # Default: treat as WebControls if asp: prefix
    if ($prefix -eq "asp") {
        return "global::System.Web.UI.WebControls.$tag"
    }
    return "global::System.Web.UI.WebControls.Literal"
}

function Get-HtmlControlType {
    param([string]$tagLower)
    switch ($tagLower) {
        "form" { return "global::System.Web.UI.HtmlControls.HtmlForm" }
        "head" { return "global::System.Web.UI.HtmlControls.HtmlHead" }
        "input" { return "global::System.Web.UI.HtmlControls.HtmlInputControl" }
        "select" { return "global::System.Web.UI.HtmlControls.HtmlSelect" }
        "textarea" { return "global::System.Web.UI.HtmlControls.HtmlTextArea" }
        "img" { return "global::System.Web.UI.HtmlControls.HtmlImage" }
        "table" { return "global::System.Web.UI.HtmlControls.HtmlTable" }
        default { return "global::System.Web.UI.HtmlControls.HtmlGenericControl" }
    }
}

function Remove-TemplateBlocks {
    param([string]$text)
    $names = @('ItemTemplate', 'EditItemTemplate', 'AlternatingItemTemplate', 'InsertItemTemplate')
    foreach ($n in $names) {
        $open = "<$n"
        $close = "</$n>"
        while ($true) {
            $i = $text.IndexOf($open, [StringComparison]::OrdinalIgnoreCase)
            if ($i -lt 0) { break }
            $j = $text.IndexOf($close, $i, [StringComparison]::OrdinalIgnoreCase)
            if ($j -lt 0) { break }
            $end = $j + $close.Length
            $text = $text.Remove($i, $end - $i)
        }
    }
    return $text
}

function Extract-Controls {
    param([string]$text)
    $text = Remove-TemplateBlocks -text $text
    $list = [System.Collections.Generic.List[object]]::new()

    # Prefixed server controls (ID before or after runat)
    $rxIdFirst = [regex]::new('<(\w+):(\w+)\b[^>]*\s(?:ID|id)="([^"]+)"[^>]*runat\s*=\s*["'']server["'']', [System.Text.RegularExpressions.RegexOptions]::IgnoreCase)
    $rxRunatFirst = [regex]::new('<(\w+):(\w+)\b[^>]*runat\s*=\s*["'']server["''][^>]*\s(?:ID|id)="([^"]+)"', [System.Text.RegularExpressions.RegexOptions]::IgnoreCase)
    foreach ($rx in @($rxIdFirst, $rxRunatFirst)) {
        foreach ($m in $rx.Matches($text)) {
            $full = Get-FullTypeName -prefix $m.Groups[1].Value -tag $m.Groups[2].Value
            $list.Add([pscustomobject]@{ Id = $m.Groups[3].Value; Type = $full })
        }
    }

    # HTML with runat server (no asp: prefix)
    $rxH1 = [regex]::new('<(?!asp:)(?!%@)(\w+)\b[^>]*\s(?:ID|id)="([^"]+)"[^>]*runat\s*=\s*["'']server["'']', [System.Text.RegularExpressions.RegexOptions]::IgnoreCase)
    $rxH2 = [regex]::new('<(?!asp:)(?!%@)(\w+)\b[^>]*runat\s*=\s*["'']server["''][^>]*\s(?:ID|id)="([^"]+)"', [System.Text.RegularExpressions.RegexOptions]::IgnoreCase)
    foreach ($rx in @($rxH1, $rxH2)) {
        foreach ($m in $rx.Matches($text)) {
            $tag = $m.Groups[1].Value
            $id = $m.Groups[2].Value
            $full = Get-HtmlControlType -tagLower $tag.ToLowerInvariant()
            $list.Add([pscustomobject]@{ Id = $id; Type = $full })
        }
    }

    # De-duplicate by Id (first wins)
    $seen = @{}
    $out = [System.Collections.Generic.List[object]]::new()
    foreach ($c in $list) {
        if (-not $seen.ContainsKey($c.Id)) {
            $seen[$c.Id] = $true
            $out.Add($c)
        }
    }
    return $out
}

function Get-InheritsFromPage {
    param([string]$firstLine)
    if ($firstLine -match 'Inherits\s*=\s*"([^"]+)"') {
        return $Matches[1].Trim()
    }
    return $null
}

function Write-DesignerFile {
    param(
        [string]$path,
        [string]$inherits,
        [System.Collections.Generic.List[object]]$controls
    )

    $ns = $null
    $className = $inherits
    if ($inherits -match '^(.+)\.([^\.]+)$') {
        $ns = $Matches[1]
        $className = $Matches[2]
    }

    $sb = [System.Text.StringBuilder]::new()
    [void]$sb.AppendLine("// <auto-generated />")
    [void]$sb.AppendLine("// Generated by tools/Generate-Designers.ps1")
    [void]$sb.AppendLine()
    if ($ns) {
        [void]$sb.AppendLine("namespace $ns")
        [void]$sb.AppendLine("{")
        [void]$sb.AppendLine("    public partial class $className")
        [void]$sb.AppendLine("    {")
    } else {
        [void]$sb.AppendLine("public partial class $className")
        [void]$sb.AppendLine("{")
    }

    $indent = if ($ns) { "        " } else { "    " }
    foreach ($c in ($controls | Sort-Object Id)) {
        [void]$sb.AppendLine("${indent}/// <summary>")
        [void]$sb.AppendLine("${indent}/// $($c.Id) control.")
        [void]$sb.AppendLine("${indent}/// </summary>")
        [void]$sb.AppendLine("${indent}protected $($c.Type) $($c.Id);")
        [void]$sb.AppendLine()
    }

    if ($ns) {
        [void]$sb.AppendLine("    }")
        [void]$sb.AppendLine("}")
    } else {
        [void]$sb.AppendLine("}")
    }

    $utf8NoBom = New-Object System.Text.UTF8Encoding $false
    [System.IO.File]::WriteAllText($path, $sb.ToString(), $utf8NoBom)
}

# --- Main ---
$aspxFiles = Get-ChildItem -Path $hostelDir -Filter "*.aspx" -File
foreach ($f in $aspxFiles) {
    $name = $f.Name
    $text = [System.IO.File]::ReadAllText($f.FullName)
    $first = (Get-Content -Path $f.FullName -TotalCount 1) -join ""
    $inherits = Get-InheritsFromPage -firstLine $first
    if (-not $inherits) { Write-Warning "Skip $name - no Inherits"; continue }

    $controls = Extract-Controls -text $text
    $outPath = Join-Path $hostelDir ($f.BaseName + ".aspx.designer.cs")
    Write-DesignerFile -path $outPath -inherits $inherits -controls $controls
    Write-Host "Wrote $outPath ($($controls.Count) controls)"
}

# Master page
$masterPath = Join-Path $hostelDir "AdminMaster.master"
$masterText = [System.IO.File]::ReadAllText($masterPath)
$masterFirst = (Get-Content -Path $masterPath -TotalCount 1) -join ""
$minherits = Get-InheritsFromPage -firstLine $masterFirst
if ($minherits) {
    $mcontrols = Extract-Controls -text $masterText
    $mout = Join-Path $hostelDir "AdminMaster.master.designer.cs"
    Write-DesignerFile -path $mout -inherits $minherits -controls $mcontrols
    Write-Host "Wrote AdminMaster.master.designer.cs ($($mcontrols.Count) controls)"
}

Write-Host "Done."
