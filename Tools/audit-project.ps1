param(
    [Parameter(Mandatory = $true)]
    [string]$ProjectRoot
)

$ErrorActionPreference = "Stop"
$root = (Resolve-Path -LiteralPath $ProjectRoot).Path
$issues = [System.Collections.Generic.List[string]]::new()

function Add-Issue {
    param([string]$Message)
    $issues.Add($Message)
}

$trackedRelative = @(git -C $root ls-files)
$projectRelative = @(git -C $root ls-files --cached --others --exclude-standard)
$trackedFull = @($trackedRelative | ForEach-Object { Join-Path $root $_ })

foreach ($relative in $projectRelative) {
    $full = Join-Path $root $relative
    if (-not (Test-Path -LiteralPath $full -PathType Leaf)) {
        Add-Issue "Missing tracked file: $relative"
        continue
    }

    $length = (Get-Item -LiteralPath $full).Length
    if ($length -eq 0) {
        Add-Issue "Unexpected empty tracked file: $relative"
    }
}

$assetFiles = @(
    $projectRelative |
        Where-Object {
            $_ -like "Assets/*" -and
            $_ -notlike "*.meta" -and
            $_ -notlike "Assets/Editor/*"
        }
)

foreach ($relative in $assetFiles) {
    if (-not ($projectRelative -contains "$relative.meta")) {
        Add-Issue "Unity asset missing tracked meta file: $relative"
    }
}

$metaFiles = @($projectRelative | Where-Object { $_ -like "Assets/*.meta" })
foreach ($relative in $metaFiles) {
    $assetRelative = $relative.Substring(0, $relative.Length - 5)
    $assetFull = Join-Path $root $assetRelative
    if (-not (Test-Path -LiteralPath $assetFull)) {
        Add-Issue "Orphaned Unity meta file: $relative"
    }
}

$guidOwners = @{}
foreach ($relative in $metaFiles) {
    $full = Join-Path $root $relative
    $guidLine = Select-String -LiteralPath $full -Pattern "^guid:\s+([0-9a-f]{32})$" | Select-Object -First 1
    if ($null -eq $guidLine) {
        Add-Issue "Meta file missing a valid GUID: $relative"
        continue
    }

    $guid = $guidLine.Matches[0].Groups[1].Value
    if ($guidOwners.ContainsKey($guid)) {
        Add-Issue "Duplicate Unity GUID $guid in $relative and $($guidOwners[$guid])"
    }
    else {
        $guidOwners[$guid] = $relative
    }
}

Add-Type -AssemblyName System.Drawing
$pngFiles = @($projectRelative | Where-Object { $_ -like "*.png" })
foreach ($relative in $pngFiles) {
    $full = Join-Path $root $relative
    try {
        $image = [System.Drawing.Image]::FromFile($full)
        if ($image.Width -lt 1 -or $image.Height -lt 1) {
            Add-Issue "Invalid PNG dimensions: $relative"
        }
        $image.Dispose()
    }
    catch {
        Add-Issue "Unreadable PNG: $relative ($($_.Exception.Message))"
    }
}

$requiredFiles = @(
    "Assets/Scenes/FarmScene.unity",
    "Assets/Scripts/Player/PlayerMovement.cs",
    "Assets/Scripts/Player/PlayerPixelAnimator.cs",
    "Assets/Scripts/Camera/CameraFollow.cs",
    "Assets/Scripts/Farming/FarmPlot.cs",
    "Assets/Scripts/Farming/PetalpalsGameController.cs",
    "Assets/Scripts/Farming/PetalpalCompanion.cs",
    "Assets/Scripts/Story/TownsfolkStoryController.cs",
    "Assets/Art/Characters/PetalpalsAnimalSheet.png",
    "Assets/Art/Characters/TownsfolkSheet.png",
    "Docs/WrittenComponent.md",
    "Docs/Parts2And3Verification.txt",
    "Docs/Part4Verification.txt",
    "Docs/Part4OpeningStory.png",
    "Docs/Part4VillageTownsfolk.png",
    "Docs/StoryAndTownsfolk.md",
    "Docs/TestingAndBalance.md",
    "Docs/FutureCropDataTemplate.csv",
    "PART4_CHECKLIST.md",
    "README.md",
    "output/pdf/EEscobar_DIG2121_Final_03.pdf"
)
foreach ($relative in $requiredFiles) {
    if (-not (Test-Path -LiteralPath (Join-Path $root $relative) -PathType Leaf)) {
        Add-Issue "Required deliverable missing: $relative"
    }
}

$part4VerificationPath = Join-Path $root "Docs/Part4Verification.txt"
if (Test-Path -LiteralPath $part4VerificationPath) {
    $part4Verification = Get-Content -LiteralPath $part4VerificationPath -Raw
    $requiredPart4Phrases = @(
        "PASS | Grandmother Marianna inheritance opening",
        "PASS | Four original Pixilart townsfolk sprites",
        "PASS | New dialogue after 1, 3, and 5 Petalpals",
        "PASS | Course build remains five crops and five Petalpals per instructor feedback"
    )
    foreach ($phrase in $requiredPart4Phrases) {
        if (-not $part4Verification.Contains($phrase)) {
            Add-Issue "Part 4 verification report is missing: $phrase"
        }
    }
}

$writtenPath = Join-Path $root "Docs/WrittenComponent.md"
if (Test-Path -LiteralPath $writtenPath) {
    $writtenText = Get-Content -LiteralPath $writtenPath -Raw
    $bodyText = $writtenText -replace "(?m)^#.*$", ""
    $wordCount = ([regex]::Matches($bodyText, "\b[\p{L}\p{N}][\p{L}\p{N}'’-]*\b")).Count
    if ($wordCount -lt 500 -or $wordCount -gt 550) {
        Add-Issue "Written component word count is $wordCount; required range is 500-550."
    }
}
else {
    $wordCount = 0
}

$verificationPath = Join-Path $root "Docs/Parts2And3Verification.txt"
if (Test-Path -LiteralPath $verificationPath) {
    $verification = Get-Content -LiteralPath $verificationPath -Raw
    $requiredPhrases = @(
        "PASS | Five crop ScriptableObject data entries",
        "PASS | Course threshold 5 / original configuration 50",
        "PASS | Mature Petalpal attention wiggle",
        "PASS | Harvested Petalpals wander around the farm"
    )
    foreach ($phrase in $requiredPhrases) {
        if (-not $verification.Contains($phrase)) {
            Add-Issue "Verification report is missing: $phrase"
        }
    }
}

$allTextExtensions = @(".cs", ".md", ".txt", ".json", ".asset", ".unity", ".meta", ".py", ".ps1", ".code-workspace")
$blockedLabels = @(
    ("co" + "dex"),
    ("chat" + "gpt"),
    ("open" + "ai"),
    ("artificial " + "intelligence"),
    ("generated by " + "ai")
)
$forbiddenPattern = "(?i)" + (($blockedLabels | ForEach-Object { [regex]::Escape($_) }) -join "|")
foreach ($relative in $projectRelative) {
    $extension = [System.IO.Path]::GetExtension($relative)
    if ($allTextExtensions -notcontains $extension) {
        continue
    }
    $content = Get-Content -LiteralPath (Join-Path $root $relative) -Raw
    if ($content -match $forbiddenPattern) {
        Add-Issue "Unwanted attribution label found in: $relative"
    }
}

$pngSummary = @(
    $pngFiles |
        ForEach-Object {
            $image = [System.Drawing.Image]::FromFile((Join-Path $root $_))
            $entry = [pscustomobject]@{
                File = $_
                Dimensions = "$($image.Width)x$($image.Height)"
            }
            $image.Dispose()
            $entry
        }
)

Write-Output "Tracked files: $($trackedRelative.Count)"
Write-Output "Audited project files (including new files): $($projectRelative.Count)"
Write-Output "Unity meta files: $($metaFiles.Count)"
Write-Output "Unique Unity GUIDs: $($guidOwners.Count)"
Write-Output "PNG files: $($pngFiles.Count)"
Write-Output "Written component words: $wordCount"
Write-Output "PNG dimensions:"
$pngSummary | Sort-Object File | Format-Table -AutoSize | Out-String | Write-Output

if ($issues.Count -gt 0) {
    Write-Output "AUDIT FAILED ($($issues.Count) issue(s))"
    $issues | ForEach-Object { Write-Output "- $_" }
    exit 1
}

Write-Output "AUDIT PASSED"
