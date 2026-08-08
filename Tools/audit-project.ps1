param(
    [Parameter(Mandatory = $true)]
    [string]$ProjectRoot
)

$ErrorActionPreference = "Stop"
$root = (Resolve-Path -LiteralPath $ProjectRoot).Path
$issues = [System.Collections.Generic.List[string]]::new()
$retiredPaths = @("Tools/generate_willowroot_art.py")

function Add-Issue {
    param([string]$Message)
    $issues.Add($Message)
}

$trackedRelative = @(git -C $root ls-files)
$projectRelative = @(
    git -C $root ls-files --cached --others --exclude-standard |
        Where-Object { $_ -notlike "PROJECT/*" -and $retiredPaths -notcontains $_ }
)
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

$expectedPngDimensions = @{
    "Assets/Art/Characters/FarmerOptions.png" = "144x288"
    "Assets/Art/Characters/TownsfolkSheet.png" = "720x48"
    "Assets/Art/Characters/TownsfolkPixilartBoard.png" = "240x144"
    "Assets/Art/Concept/FinalPixilartImportArchive.png" = "1600x920"
}
foreach ($relative in $expectedPngDimensions.Keys) {
    $full = Join-Path $root $relative
    if (-not (Test-Path -LiteralPath $full -PathType Leaf)) {
        continue
    }
    $image = [System.Drawing.Image]::FromFile($full)
    $actual = "$($image.Width)x$($image.Height)"
    $image.Dispose()
    if ($actual -ne $expectedPngDimensions[$relative]) {
        Add-Issue "$relative is $actual; expected $($expectedPngDimensions[$relative]) for the final animation grid."
    }
}

$gameplayEvidence = @($pngFiles | Where-Object { $_ -like "Screenshots/Gameplay/*.png" })
$pixilartEvidence = @($pngFiles | Where-Object { $_ -like "Screenshots/Pixilart/*.png" })
if ($gameplayEvidence.Count -ne 10) {
    Add-Issue "Final gameplay evidence contains $($gameplayEvidence.Count) PNGs; expected 10."
}
if ($pixilartEvidence.Count -ne 10) {
    Add-Issue "Final Pixilart evidence contains $($pixilartEvidence.Count) PNGs; expected 10."
}

$gameplay720Count = 0
$gameplay1080Count = 0
foreach ($relative in $gameplayEvidence) {
    $image = [System.Drawing.Image]::FromFile((Join-Path $root $relative))
    $actual = "$($image.Width)x$($image.Height)"
    $image.Dispose()
    if ($actual -eq "1280x720") {
        $gameplay720Count++
    }
    elseif ($actual -eq "1920x1080") {
        $gameplay1080Count++
    }
    else {
        Add-Issue "Unexpected final gameplay evidence dimensions: $relative is $actual."
    }
}
if ($gameplay720Count -ne 7 -or $gameplay1080Count -ne 3) {
    Add-Issue "Final gameplay evidence dimensions are $gameplay720Count at 1280x720 and $gameplay1080Count at 1920x1080; expected 7 and 3."
}

foreach ($relative in $pixilartEvidence) {
    $image = [System.Drawing.Image]::FromFile((Join-Path $root $relative))
    $actual = "$($image.Width)x$($image.Height)"
    $image.Dispose()
    if ($actual -ne "1574x824") {
        Add-Issue "Unexpected final Pixilart evidence dimensions: $relative is $actual; expected 1574x824."
    }
}

$requiredFiles = @(
    "Assets/Scenes/FarmScene.unity",
    "Assets/Audio/JuneSongbirds.ogg",
    "Assets/Audio/JuneSongbirds.ogg.meta",
    "Assets/Scripts/Player/PlayerMovement.cs",
    "Assets/Scripts/Player/PlayerPixelAnimator.cs",
    "Assets/Scripts/Camera/CameraFollow.cs",
    "Assets/Scripts/Farming/FarmPlot.cs",
    "Assets/Scripts/Farming/PetalpalsGameController.cs",
    "Assets/Scripts/Farming/PetalpalCompanion.cs",
    "Assets/Scripts/Story/TownsfolkStoryController.cs",
    "Assets/Editor/FinalArtGenerator.cs",
    "Assets/Art/Characters/FarmerOptions.png",
    "Assets/Art/Characters/PetalpalsAnimalSheet.png",
    "Assets/Art/Characters/TownsfolkSheet.png",
    "Assets/Art/Characters/TownsfolkPixilartBoard.png",
    "Assets/Art/Buildings/farmer_house.png",
    "Assets/Art/Buildings/village_shop.png",
    "Assets/Art/Environment/WillowrootFarmTileset.png",
    "Assets/Art/Concept/FinalPixilartImportArchive.png",
    "Docs/WrittenComponent.md",
    "Docs/Parts2And3Verification.txt",
    "Docs/Part4Verification.txt",
    "Docs/FinalGameplayVerification.txt",
    "Docs/Part4OpeningStory.png",
    "Docs/Part4VillageTownsfolk.png",
    "Docs/FinalShopPreview.png",
    "Docs/FinalInventoryPreview.png",
    "Docs/FinalPetalDexPreview.png",
    "Docs/StoryAndTownsfolk.md",
    "Docs/TestingAndBalance.md",
    "Docs/LegacyEvidenceNotice.md",
    "Docs/AudioCredits.md",
    "Docs/ConceptAndPitch.md",
    "Docs/PixilartArtwork.md",
    "Docs/WillowrootEarthPalette.md",
    "Docs/FutureCropDataTemplate.csv",
    "PART4_CHECKLIST.md",
    "README.md",
    "Tools/generate_final_report.py",
    "output/pdf/EEscobar_DIG2121_Final_04.pdf"
)
foreach ($relative in $requiredFiles) {
    if (-not (Test-Path -LiteralPath (Join-Path $root $relative) -PathType Leaf)) {
        Add-Issue "Required deliverable missing: $relative"
    }
}

$polishSourceChecks = @{
    "Assets/Editor/FinalArtGenerator.cs" = @(
        "NewTexture(144, 288, Transparent)",
        "NewTexture(720, 48, Transparent)"
    )
    "Assets/Scripts/Farming/PetalpalCompanion.cs" = @(
        "DrawBubblePanel(bubble)",
        "new Color32(255, 253, 246, 255)"
    )
    "Assets/Scripts/Farming/PetalpalsGameController.cs" = @(
        "firstPetalpalCrop",
        "FIRST FRIEND",
        "for your whole life"
    )
    "Assets/Scripts/Story/TownsfolkStoryController.cs" = @(
        "eagerly waiting to talk to you",
        "The first Petalpal will choose you as a lifelong friend"
    )
}
foreach ($relative in $polishSourceChecks.Keys) {
    $full = Join-Path $root $relative
    if (-not (Test-Path -LiteralPath $full -PathType Leaf)) {
        continue
    }
    $content = Get-Content -LiteralPath $full -Raw
    foreach ($phrase in $polishSourceChecks[$relative]) {
        if (-not $content.Contains($phrase)) {
            Add-Issue "Latest polish source check is missing '$phrase' in $relative"
        }
    }
}

$polishDocumentChecks = @{
    "README.md" = @(
        "eighteen 48 x 48 frames",
        "fifteen 48 x 48 frames",
        "lifelong first friend",
        "EneidaMariaEsc",
        "Petalpals",
        "StarterCrops",
        "FarmTiles",
        "Farmhouse",
        "FarmMarket",
        "Farmers48",
        "named editor autosaves",
        "You have (6) uploaded art pending approval"
    )
    "Docs/PixilartArtwork.md" = @(
        "144 x 288 sheet containing eighteen 48 x 48 frames",
        "720 x 48 sheet containing fifteen 48 x 48 frames",
        "TownsfolkPixilartBoard.png",
        "Saved/queued; pending public approval",
        "not saved online"
    )
    "Docs/StoryAndTownsfolk.md" = @(
        "eagerly waiting to talk",
        "first Petalpal harvested is reserved for the player",
        "words so a seven-year-old can understand"
    )
    "Docs/LegacyEvidenceNotice.md" = @(
        "Historical evidence",
        "Current final evidence",
        "1280 x 720",
        "CLOSE TAB",
        "world-space character and building labels",
        "does **not** claim that a separate full 1920 x 1080 manual playthrough was completed",
        "output/pdf/EEscobar_DIG2121_Final_04.pdf"
    )
    "Tools/generate_final_report.py" = @(
        "require_fresh_capture",
        "Stale Unity capture",
        "TownsfolkPixilartBoard.png",
        "EneidaMariaEsc",
        "Eighteen named editor autosaves",
        "You have (6) uploaded art pending approval"
    )
}
foreach ($relative in $polishDocumentChecks.Keys) {
    $full = Join-Path $root $relative
    if (-not (Test-Path -LiteralPath $full -PathType Leaf)) {
        continue
    }
    $content = Get-Content -LiteralPath $full -Raw
    foreach ($phrase in $polishDocumentChecks[$relative]) {
        if (-not $content.Contains($phrase)) {
            Add-Issue "Latest polish documentation is missing '$phrase' in $relative"
        }
    }
}

$part4VerificationPath = Join-Path $root "Docs/Part4Verification.txt"
if (Test-Path -LiteralPath $part4VerificationPath) {
    $part4Verification = Get-Content -LiteralPath $part4VerificationPath -Raw
    $requiredPart4Phrases = @(
        "Grandmother Marianna one-page inheritance letter",
        "Rowan, Maeve, Jun",
        "Every neighbor follows introduction, linked Petalpal memory, and closing story; completion counts only on close",
        "requires five Petalpals plus four closed final stories",
        "post-Continue reopen control",
        "Five crops, five Petalpals, five-second days, and five-harvest demo threshold"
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
        "18 symmetrical farm plots",
        "Course threshold 5 / original concept threshold 50",
        "Farmhouse and Willowroot Market are at y=6.7",
        "dynamic home label and SEED-free market sign",
        "Inventory, economy, counters, exact sixth",
        "safe roaming bound systems",
        "Assets/Audio/JuneSongbirds.ogg"
    )
    foreach ($phrase in $requiredPhrases) {
        if (-not $verification.Contains($phrase)) {
            Add-Issue "Verification report is missing: $phrase"
        }
    }
    if (-not $verification.Contains("Cobkin, Berribloom, Rootrunner, Gourdling, and Cloudroot") -and
        -not $verification.Contains("fictional Petalpal species")) {
        Add-Issue "Verification report is missing the five fictional Petalpal species check."
    }
}

$finalVerificationPath = Join-Path $root "Docs/FinalGameplayVerification.txt"
if (Test-Path -LiteralPath $finalVerificationPath) {
    $finalVerification = Get-Content -LiteralPath $finalVerificationPath -Raw
    $requiredFinalPhrases = @(
        "The first harvested Petalpal is remembered as the player's lifelong first friend",
        "All five 48-pixel townsfolk designs include idle, breathe, and blink-wave frames",
        "The first Petalpal belongs to the player; the other four map one-to-one to the four neighbors",
        "Final stories count only when closed; Marianna's letter waits for five Petalpals and all four closures",
        "After Continue, a top-right control can reopen Marianna's final letter",
        "Core, story, setup, and Petalpal UI fonts are at least 20px",
        "Normal, hover, active, focused, and selected button states keep dark readable text"
    )
    foreach ($phrase in $requiredFinalPhrases) {
        if (-not $finalVerification.Contains($phrase)) {
            Add-Issue "Final gameplay verification record is missing: $phrase"
        }
    }
}

$audioCreditsPath = Join-Path $root "Docs/AudioCredits.md"
$birdAudioPath = Join-Path $root "Assets/Audio/JuneSongbirds.ogg"
if (Test-Path -LiteralPath $audioCreditsPath -PathType Leaf) {
    $audioCredits = Get-Content -LiteralPath $audioCreditsPath -Raw
    $requiredAudioPhrases = @(
        "June Songbirds",
        "Google Actions Sound Library",
        "Animals",
        "Accessed and downloaded: August 7, 2026",
        "https://actions.google.com/sounds/v1/animals/june_songbirds.ogg",
        "https://developers.google.com/assistant/tools/sound-library/animals",
        "CC BY 4.0",
        "https://creativecommons.org/licenses/by/4.0/",
        "Assets/Audio/JuneSongbirds.ogg",
        "Ogg Opus",
        "Ogg Vorbis",
        "Unity 2022",
        "successfully imported",
        "assigned",
        "loop",
        "0 runtime log issues"
    )
    foreach ($phrase in $requiredAudioPhrases) {
        if (-not $audioCredits.Contains($phrase)) {
            Add-Issue "Audio credit record is missing: $phrase"
        }
    }
    if (-not (Test-Path -LiteralPath $birdAudioPath -PathType Leaf)) {
        Add-Issue "Downloaded June Songbirds OGG is missing from its documented Unity path."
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
