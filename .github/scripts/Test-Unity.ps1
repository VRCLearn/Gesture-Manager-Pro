param(
    [string]$Editor = $env:GMP_UNITY_EDITOR,
    [string]$SdkProject = $env:GMP_SDK_PROJECT
)

$ErrorActionPreference = 'Stop'
if (!$Editor -or !(Test-Path -LiteralPath $Editor -PathType Leaf)) { throw 'Set GMP_UNITY_EDITOR to Unity.exe.' }
if (!$SdkProject -or !(Test-Path -LiteralPath $SdkProject -PathType Container)) { throw 'Set GMP_SDK_PROJECT to a Unity project with the Avatars SDK.' }
$root = (Resolve-Path "$PSScriptRoot/../..").Path
# Leave room for deeply nested SDK resources under Unity's Windows path limit.
$fixture = Join-Path $root "Output~/U-$([guid]::NewGuid().ToString('N').Substring(0, 8))"
python -B "$PSScriptRoot/prepare_vr_fixture.py" --sdk-project $SdkProject --output $fixture
if ($LASTEXITCODE -ne 0) { throw 'Unity fixture preparation failed.' }

foreach ($suite in 'UnityProChecks', 'UnityProPlayChecks') {
    $log = Join-Path $fixture "$suite.log"
    $arguments = @('-batchmode', '-projectPath', ('"{0}"' -f $fixture), '-executeMethod', "$suite.Run", '-logFile', ('"{0}"' -f $log))
    $process = Start-Process -FilePath $Editor -ArgumentList $arguments -PassThru -Wait -WindowStyle Hidden
    $marker = if ($suite -eq 'UnityProChecks') { '[Pro Unity validation] PASS:' } else { '[Pro Play validation] PASS:' }
    $passed = Select-String -LiteralPath $log -SimpleMatch $marker
    if ($process.ExitCode -ne 0 -or !$passed) {
        Select-String -LiteralPath $log -Pattern 'validation\] FAIL|error CS|Aborting batchmode' -Context 0, 6
        Get-Content -LiteralPath $log -Tail 10
        throw "$suite failed. See $log"
    }
    $passed.Line
}
