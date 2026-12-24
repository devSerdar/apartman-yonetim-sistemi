<#
    Kurulum dosyasını tek komutla üretir:
        powershell -ExecutionPolicy Bypass -File kurulum\derle.ps1

    1) Uygulamayı .NET kurulu olmayan bilgisayarda da çalışacak şekilde kurulum\publish içine yayınlar.
    2) Inno Setup ile kurulum\cikti\ApartmanYonetimKurulum.exe dosyasını derler.
#>
$ErrorActionPreference = 'Stop'

$kok     = Split-Path $PSScriptRoot -Parent
$proje   = Join-Path $kok 'src\ApartmanYonetim.UI\ApartmanYonetim.UI.csproj'
$betik   = Join-Path $PSScriptRoot 'ApartmanYonetim.iss'
$publish = Join-Path $PSScriptRoot 'publish'
$cikti   = Join-Path $PSScriptRoot 'cikti'
$setup   = Join-Path $cikti 'ApartmanYonetimKurulum.exe'
# Ara dosyalar src altındaki bin/obj klasörlerine karışmasın diye geçici klasörde tutulur.
$ara     = Join-Path ([IO.Path]::GetTempPath()) ("ApartmanYonetim-" + [guid]::NewGuid().ToString('N'))

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) { throw '.NET SDK (dotnet) bulunamadı.' }

$iscc = @(
    "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe",
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "$env:ProgramFiles\Inno Setup 6\ISCC.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) { throw 'Inno Setup 6 bulunamadı. Kurmak için: winget install JRSoftware.InnoSetup' }

foreach ($klasor in $publish, $cikti) {
    if (Test-Path $klasor) { Remove-Item $klasor -Recurse -Force }
}

try {
    Write-Host '1/2 Uygulama yayınlanıyor...' -ForegroundColor Cyan
    dotnet publish $proje -c Release -r win-x64 --self-contained true --artifacts-path $ara -o $publish -p:DebugType=none -p:DebugSymbols=false
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish başarısız oldu (kod $LASTEXITCODE)." }

    # Eksik olduğunda program ancak çalışırken hata vereceği için baştan denetlenir.
    foreach ($ad in 'ApartmanYonetim.UI.exe', 'coreclr.dll', 'e_sqlite3.dll', 'DevExpress.XtraReports.v26.2.dll', 'DevExpress.XtraPrinting.v26.2.dll',
                     'DevExpress.XtraGrid.v26.2.dll', 'DevExpress.XtraBars.v26.2.dll', 'DevExpress.XtraEditors.v26.2.dll', 'ApartmanYonetim.UI.resources.dll') {
        if (-not (Get-ChildItem $publish -Recurse -Filter $ad)) { throw "Yayın çıktısında $ad yok." }
    }

    Write-Host '2/2 Kurulum dosyası derleniyor...' -ForegroundColor Cyan
    & $iscc /Qp $betik
    if ($LASTEXITCODE -ne 0) { throw "Inno Setup derlemesi başarısız oldu (kod $LASTEXITCODE)." }
    if (-not (Test-Path $setup)) { throw "Kurulum dosyası oluşmadı: $setup" }
}
finally {
    if (Test-Path $ara) { Remove-Item $ara -Recurse -Force -ErrorAction SilentlyContinue }
}

$boyut = (Get-Item $setup).Length / 1MB
Write-Host ("Hazır: {0} ({1:N1} MB)" -f $setup, $boyut) -ForegroundColor Green
