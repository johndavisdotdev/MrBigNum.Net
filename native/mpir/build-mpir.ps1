param(
  [Parameter(Mandatory = $true)][string]$Rid,
  [Parameter(Mandatory = $true)][string]$RepositoryUrl,
  [Parameter(Mandatory = $true)][string]$Commit,
  [Parameter(Mandatory = $true)][string]$SourceDir,
  [Parameter(Mandatory = $true)][string]$BuildRoot,
  [Parameter(Mandatory = $true)][string]$OutDir,
  [Parameter(Mandatory = $true)][string]$StagedLibrary
)

$ErrorActionPreference = 'Stop'

if ($Rid -ne 'win-x64') {
  throw "MPIR MSVC build is only supported for win-x64, got '$Rid'."
}

if (-not (Test-Path (Join-Path $SourceDir '.git'))) {
  if (Test-Path $SourceDir) { Remove-Item -Recurse -Force $SourceDir }
  git clone --no-tags --depth 1 $RepositoryUrl $SourceDir
}

git -C $SourceDir fetch --no-tags --depth 1 origin $Commit
git -C $SourceDir checkout --detach $Commit
git -C $SourceDir reset --hard $Commit
git -C $SourceDir clean -xdf

New-Item -ItemType Directory -Force -Path $BuildRoot, $OutDir | Out-Null

$project = Join-Path $SourceDir 'build.vc17/dll_mpir_core2/dll_mpir_core2.vcxproj'
MSBuild $project /m /t:Rebuild /p:Configuration=Release /p:Platform=x64

$upstreamOut = Join-Path $SourceDir 'dll/x64/Release'
$sourceDll = Join-Path $upstreamOut 'mpir.dll'
if (-not (Test-Path $sourceDll)) {
  throw "Expected MPIR DLL was not produced: $sourceDll"
}

Copy-Item -Force $sourceDll (Join-Path $OutDir $StagedLibrary)
if (Test-Path (Join-Path $upstreamOut 'mpir.lib')) {
  Copy-Item -Force (Join-Path $upstreamOut 'mpir.lib') (Join-Path $OutDir 'libmpir.lib')
}

$includeDir = Join-Path $OutDir 'include/mpir'
$licenseDir = Join-Path $OutDir 'licenses/mpir'
New-Item -ItemType Directory -Force -Path $includeDir, $licenseDir | Out-Null
foreach ($header in 'mpir.h', 'mpirxx.h', 'config.h', 'gmp-mparam.h') {
  $candidate = Join-Path $upstreamOut $header
  if (-not (Test-Path $candidate)) { $candidate = Join-Path $SourceDir $header }
  if (Test-Path $candidate) { Copy-Item -Force $candidate (Join-Path $includeDir $header) }
}
foreach ($license in 'LICENSE', 'COPYING', 'COPYING.LIB') {
  Copy-Item -Force (Join-Path $SourceDir $license) (Join-Path $licenseDir $license)
}

$probeSource = Join-Path $BuildRoot 'mpir_abi_probe.c'
Set-Content -Path $probeSource -Encoding ASCII -Value @'
#include "mpir.h"
int main(void) { return sizeof(mpir_ui) == 8 ? 0 : 1; }
'@
$probeExe = Join-Path $BuildRoot 'mpir_abi_probe.exe'
cl /nologo /I"$includeDir" $probeSource /Fe:$probeExe
& $probeExe
if ($LASTEXITCODE -ne 0) { throw 'sizeof(mpir_ui) ABI probe failed for win-x64.' }

$loadSource = Join-Path $BuildRoot 'mpir_load_smoke.c'
Set-Content -Path $loadSource -Encoding ASCII -Value @'
#include <windows.h>
int main(int argc, char **argv) {
  HMODULE lib = LoadLibraryA(argv[1]);
  if (lib == 0) return 1;
  return GetProcAddress(lib, "__mpir_version") == 0 ? 2 : 0;
}
'@
$loadExe = Join-Path $BuildRoot 'mpir_load_smoke.exe'
cl /nologo $loadSource /Fe:$loadExe
& $loadExe (Join-Path $OutDir $StagedLibrary)
if ($LASTEXITCODE -ne 0) { throw 'MPIR DLL load smoke check failed.' }

$hash = Get-FileHash -Algorithm SHA256 (Join-Path $OutDir $StagedLibrary)
"$($hash.Hash.ToLowerInvariant())  $StagedLibrary" | Tee-Object -FilePath (Join-Path $OutDir "$StagedLibrary.sha256")

Write-Host "Built $StagedLibrary for $Rid from $RepositoryUrl@$Commit"