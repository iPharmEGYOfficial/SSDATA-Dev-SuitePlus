# Inspect-ApiProject.ps1
# فحص شامل لملفات وإعدادات وحزم وبناء مشروع ASP.NET Core Web API قبل التشغيل

param(
    [string]$ProjectPath = "C:\Dev\SsdataApi\Ssdata.Api"
)

Write-Host "=== 1. التحقق من وجود مسار المشروع وملف .csproj ===" -ForegroundColor Cyan
if (-not (Test-Path -Path $ProjectPath -PathType Container)) {
    Write-Error "المسار غير موجود: $ProjectPath"
    exit 1
}

Set-Location -Path $ProjectPath
$csproj = Get-ChildItem -Path $ProjectPath -Filter "*.csproj" | Select-Object -First 1
if (-not $csproj) {
    Write-Error "لم يتم العثور على ملف .csproj داخل $ProjectPath"
    exit 1
}
Write-Host "[OK] ملف المشروع: $($csproj.FullName)" -ForegroundColor Green

Write-Host "`n=== 2. عرض شجرة الملفات والمجلدات (باستثناء bin و obj) ===" -ForegroundColor Cyan
Get-ChildItem -Path $ProjectPath -Recurse -File |
    Where-Object { $_.FullName -notmatch "\\(bin|obj)\\" } |
    Select-Object @{Name="RelativePath";Expression={$_.FullName.Substring($ProjectPath.Length + 1)}}, Length, LastWriteTime |
    Format-Table -AutoSize

Write-Host "`n=== 3. فحص حزم NuGet المثبتة ===" -ForegroundColor Cyan
dotnet list package

Write-Host "`n=== 4. فحص إعدادات appsettings.json (بدون إظهار الأسرار كاملة) ===" -ForegroundColor Cyan
$appSettingsPath = Join-Path $ProjectPath "appsettings.json"
if (Test-Path $appSettingsPath) {
    $cfg = Get-Content -Path $appSettingsPath -Raw | ConvertFrom-Json
    Write-Host "ConnectionStrings.SsdataConnection: $($cfg.ConnectionStrings.SsdataConnection)"
    Write-Host "Jwt.Issuer: $($cfg.Jwt.Issuer) | Jwt.Audience: $($cfg.Jwt.Audience) | Jwt.ExpireMinutes: $($cfg.Jwt.ExpireMinutes)"
    $keyLen = if ($cfg.Jwt.Key) { $cfg.Jwt.Key.Length } else { 0 }
    Write-Host "Jwt.Key Length: $keyLen characters (يجب أن يكون 32 حرفاً أو أكثر)"
} else {
    Write-Warning "ملف appsettings.json غير موجود!"
}

Write-Host "`n=== 5. فحص وجود أخطاء في الأكواد ومحاولة البناء (dotnet build --no-restore) ===" -ForegroundColor Cyan
dotnet build --no-restore
if ($LASTEXITCODE -eq 0) {
    Write-Host "[OK] نجح البناء (Build) بدون أخطاء!" -ForegroundColor Green
} else {
    Write-Warning "فشل البناء (Build). راجع الأخطاء الظاهرة أعلاه."
}