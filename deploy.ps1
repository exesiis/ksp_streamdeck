# Builds the mod and copies it to the game's GameData folder.
# Usage: powershell -ExecutionPolicy Bypass -File deploy.ps1 [-GameDir <game folder>]
# Without -GameDir, the game is looked for in your Steam libraries.
# To remove the mod, delete GameData/ksp_streamdeck.
param([string]$GameDir = '')

$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$exe = 'KSP_x64.exe'

if (-not $GameDir) {
	$steam = (Get-ItemProperty 'HKCU:\Software\Valve\Steam' -ErrorAction SilentlyContinue).SteamPath
	if ($steam) {
		$libraries = @($steam)
		$vdf = Join-Path $steam 'steamapps\libraryfolders.vdf'
		if (Test-Path -LiteralPath $vdf) {
			foreach ($m in [regex]::Matches((Get-Content -LiteralPath $vdf -Raw), '"path"\s+"([^"]+)"')) { $libraries += ($m.Groups[1].Value -replace '\\\\', '\') }
		}
		$GameDir = $libraries | ForEach-Object { Join-Path $_ 'steamapps\common\Kerbal Space Program' } |
			Where-Object { Test-Path -LiteralPath (Join-Path $_ $exe) } | Select-Object -First 1
	}
	if (-not $GameDir) { throw "Game not found. Run again with -GameDir `"C:\path\to\Kerbal Space Program`" (the folder that contains $exe)." }
	Write-Host "Game found: $GameDir"
}
elseif (-not (Test-Path -LiteralPath (Join-Path $GameDir $exe))) { throw "$exe not found in '$GameDir'. Check the -GameDir path." }

if (Get-Process KSP_x64 -ErrorAction SilentlyContinue) { throw 'KSP is running: close the game before deploying.' }

dotnet build "$here\Ksp1StreamDeck.csproj" -c Release -nologo -v q -p:GameDir=$GameDir
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }

$target = Join-Path $GameDir 'GameData\ksp_streamdeck'
New-Item -ItemType Directory -Force $target | Out-Null
Copy-Item "$here\bin\Release\net472\Ksp1StreamDeck.dll" $target -Force
Write-Host "Mod deployed to $target"
