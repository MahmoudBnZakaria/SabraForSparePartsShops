# =====================================================================================
#  صبرة لإدارة محل قطع غيار السيارات — setup-and-run.ps1
#  ------------------------------------------------------------------------------------
#  دبل كليك على setup-and-run.cmd (أو كليك يمين على الملف ده → Run with PowerShell).
#  السكريبت بيعمل أربع حاجات:
#     1) يتأكد إن SQL Server شغال
#     2) يعمل قاعدة البيانات لو مش موجودة
#     3) يولّد بيانات تجريبية كبيرة لو الداتابيز جديدة
#     4) يبني المشروع ويشغّل البرنامج
#
#  كل خطوة بتطبع رسالة عربي واضحة. لو حاجة فشلت بيقول السبب واللي تعمله، مش stack trace.
#
#  اختياري:
#     -Scale 10              بيانات أكبر (2,400 صنف / 3,200 فاتورة)
#     -Instance ".\SQLEXPRESS"   لو السيرفر مش الافتراضي
#     -SkipData              من غير بيانات تجريبية
#     -ForceDemoData         يمسح البيانات التجارية الموجودة ويولّد بيانات تجريبية بدالها
#                            (مش بيشتغل من غير السويتش ده لو فيه أي بيانات حقيقية)
#     -NoBuild               من غير إعادة بناء (لو مبني قبل كده)
# =====================================================================================

param(
    [int]$Scale = 1,
    [string]$Instance = '',
    [switch]$SkipData,
    [switch]$ForceDemoData,
    [switch]$NoBuild,
    [switch]$NoPause
)

$ErrorActionPreference = 'Stop'

# أي خطأ غير متوقع بيوصل هنا — بنطبع سبب مفهوم بدل stack trace
trap {
    Write-Host ''
    Write-Host '  ----------------------------------------------------------------' -ForegroundColor Red
    Write-Host '   حصل خطأ غير متوقع والسكريبت وقف' -ForegroundColor Red
    Write-Host '  ----------------------------------------------------------------' -ForegroundColor Red
    Write-Host ''
    Write-Host "  السبب: $($_.Exception.Message)" -ForegroundColor Yellow
    Write-Host ''
    Write-Host '  جرّب تشغّل setup-and-run.cmd تاني. لو الخطأ اتكرر، ابعت السطر اللي فوق للمطور.' -ForegroundColor White
    Write-Host ''
    if (-not $NoPause) { Read-Host '  اضغط Enter عشان تقفل النافذة' | Out-Null }
    exit 1
}

$script:Root     = Split-Path -Parent $MyInvocation.MyCommand.Path
$script:DbName   = 'SabraForSparePartsDatabase'
$script:Instance = $null
$script:Warnings = New-Object System.Collections.ArrayList

# -------------------------------------------------------------------------------------
#  طباعة
# -------------------------------------------------------------------------------------
function Write-Head($text) {
    Write-Host ''
    Write-Host ('=' * 72) -ForegroundColor DarkCyan
    Write-Host "  $text" -ForegroundColor Cyan
    Write-Host ('=' * 72) -ForegroundColor DarkCyan
}
function Write-Step($n, $text) { Write-Host ''; Write-Host "[$n] $text" -ForegroundColor White }
function Write-Ok($text)       { Write-Host "    OK  $text" -ForegroundColor Green }
function Write-Info($text)     { Write-Host "    ..  $text" -ForegroundColor Gray }
function Write-Warn($text)     { Write-Host "    !!  $text" -ForegroundColor Yellow; [void]$script:Warnings.Add($text) }
function Write-Fail($text)     { Write-Host "    XX  $text" -ForegroundColor Red }

function Stop-WithMessage($title, $reason, $action) {
    Write-Host ''
    Write-Host '  ----------------------------------------------------------------' -ForegroundColor Red
    Write-Host "   $title" -ForegroundColor Red
    Write-Host '  ----------------------------------------------------------------' -ForegroundColor Red
    Write-Host ''
    Write-Host "  السبب: $reason" -ForegroundColor Yellow
    Write-Host ''
    Write-Host "  اللي تعمله: $action" -ForegroundColor White
    Write-Host ''
    if (-not $NoPause) { Read-Host '  اضغط Enter عشان تقفل النافذة' | Out-Null }
    exit 1
}

# -------------------------------------------------------------------------------------
#  اتصال
# -------------------------------------------------------------------------------------
function New-ConnectionString($instance, $database) {
    return "Server=$instance;Database=$database;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=5;Application Name=Sabra Setup"
}

function New-SqlConnection($database) {
    $cs = New-ConnectionString $script:Instance $database
    return New-Object -TypeName System.Data.SqlClient.SqlConnection -ArgumentList $cs
}

function Test-Instance($instance) {
    $conn = $null
    try {
        $cs = New-ConnectionString $instance 'master'
        $conn = New-Object -TypeName System.Data.SqlClient.SqlConnection -ArgumentList $cs
        $conn.Open()
        return $true
    }
    catch { return $false }
    finally { if ($conn) { $conn.Dispose() } }
}

function Invoke-Scalar($sql, $database) {
    if (-not $database) { $database = 'master' }
    $conn = New-SqlConnection $database
    try {
        $conn.Open()
        $cmd = $conn.CreateCommand()
        $cmd.CommandText = $sql
        $cmd.CommandTimeout = 600
        return $cmd.ExecuteScalar()
    }
    finally { $conn.Dispose() }
}

# بيقسّم ملف SQL على GO (زي sqlcmd) وينفّذ كل batch لوحده على نفس الاتصال
function Invoke-SqlFile($path, $database, $tolerate) {
    if (-not (Test-Path -LiteralPath $path)) { throw "الملف مش موجود: $path" }
    if (-not $database) { $database = $script:DbName }

    $text = [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8)
    $batches = [regex]::Split($text, '(?im)^\s*GO\s*(?:--.*)?$')

    $conn = New-SqlConnection $database
    try {
        $conn.Open()
        foreach ($batch in $batches) {
            if ([string]::IsNullOrWhiteSpace($batch)) { continue }
            $cmd = $conn.CreateCommand()
            $cmd.CommandText = $batch
            $cmd.CommandTimeout = 900
            try { [void]$cmd.ExecuteNonQuery() }
            catch {
                $msg = $_.Exception.Message
                $skip = $false
                foreach ($p in $tolerate) { if ($msg -match $p) { $skip = $true } }
                if ($skip) { Write-Warn "اتخطى بيان مش مدعوم على النسخة دي: $msg" }
                else { throw "$([System.IO.Path]::GetFileName($path)): $msg" }
            }
            finally { $cmd.Dispose() }
        }
    }
    finally { $conn.Dispose() }
}

# -------------------------------------------------------------------------------------
#  بداية
# -------------------------------------------------------------------------------------
try { $Host.UI.RawUI.WindowTitle = 'صبرة - التجهيز والتشغيل' } catch { }
Write-Head 'صبرة لإدارة محل قطع غيار السيارات — تجهيز وتشغيل'
Write-Info "مجلد المشروع: $script:Root"

try { Add-Type -AssemblyName System.Data -ErrorAction Stop }
catch { Stop-WithMessage 'مكتبة الاتصال مش موجودة' $_.Exception.Message 'شغّل الملف من PowerShell بتاع ويندوز (مش PowerShell ISE بتاع حزمة تانية).' }

# -------------------------------------------------------------------------------------
#  1) SQL Server
# -------------------------------------------------------------------------------------
Write-Step 1 'بندور على SQL Server...'

$candidates = @()
if ($Instance -ne '') { $candidates += $Instance }
$candidates += @('.', '.\SQLEXPRESS', '(localdb)\MSSQLLocalDB')

foreach ($c in $candidates) {
    Write-Info "بنجرب $c ..."
    if (Test-Instance $c) { $script:Instance = $c; Write-Ok "اتصلنا بـ $c"; break }
}

if (-not $script:Instance) {
    $services = @()
    try { $services = @(Get-Service -Name 'MSSQL*' -ErrorAction SilentlyContinue) } catch { $services = @() }
    $running  = @($services | Where-Object { $_.Status -eq 'Running' })
    $stopped  = @($services | Where-Object { $_.Status -ne 'Running' })

    if ($running.Count -gt 0) {
        Stop-WithMessage 'مفيش اتصال بـ SQL Server' `
            "الخدمة $($running[0].Name) شغالة، بس مفيش اتصال بالاسم الافتراضي. يعني السيرفر متثبت باسم تاني." `
            'افتح SSMS وشوف اسم السيرفر اللي بتتصل بيه، وبعدين شغّل من موجه الأوامر: setup-and-run.cmd -Instance "اسم السيرفر"'
    }
    elseif ($stopped.Count -gt 0) {
        Stop-WithMessage 'SQL Server متوقف' `
            "الخدمة $($stopped[0].Name) موجودة بس مش شغالة." `
            'اضغط زرار ويندوز، اكتب services.msc، دور على خدمة SQL Server، كليك يمين و Start. وبعدين شغّل الملف ده تاني.'
    }
    else {
        Stop-WithMessage 'SQL Server مش متثبت' `
            'مفيش أي خدمة SQL Server على الجهاز.' `
            'نزّل SQL Server 2022 Express (مجاني) من موقع مايكروسوفت، ثبّته بالإعدادات الافتراضية، وبعدين شغّل الملف ده تاني.'
    }
}

# -------------------------------------------------------------------------------------
#  2) قاعدة البيانات
# -------------------------------------------------------------------------------------
Write-Step 2 'بنشوف قاعدة البيانات...'

$dbExists = $false
try {
    $id = Invoke-Scalar "SELECT DB_ID(N'$script:DbName')" 'master'
    if ($null -ne $id -and $id -isnot [System.DBNull]) { $dbExists = ([int]$id -gt 0) }
}
catch {
    Stop-WithMessage 'مش قادر أقرأ من SQL Server' $_.Exception.Message 'اتأكد إن حساب ويندوز بتاعك عنده دخول على SQL Server (Windows Authentication).'
}

$freshInstall = $false

if (-not $dbExists) {
    Write-Info "قاعدة $script:DbName مش موجودة — بننشئها من الأول."

    # 01 لازم يشتغل على master (جواه CREATE DATABASE). الباقي على الداتابيز نفسها.
    Write-Info 'إنشاء الداتابيز'
    # مستوى التوافق 160 محتاج SQL Server 2022. على 2019 بيرمي خطأ وبنكمّل.
    $tolerate = @('compatibility level', 'COMPATIBILITY_LEVEL', 'مستوى التوافق')
    try { Invoke-SqlFile (Join-Path $script:Root 'database\01_create_database.sql') 'master' $tolerate }
    catch { Stop-WithMessage 'فشل إنشاء قاعدة البيانات' "$($_.Exception.Message)" 'اتأكد إن حسابك Administrator على الجهاز، وإن نسخة SQL Server 2019 أو أحدث.' }

    foreach ($s in @(
        @{ File = 'database\02_schema.sql';              Name = 'الجداول والفهارس والـViews' },
        @{ File = 'database\03_procedures.sql';          Name = 'الإجراءات المخزنة' },
        @{ File = 'database\05_seed_reference_data.sql'; Name = 'البيانات المرجعية' },
        @{ File = 'database\06_add_deferred_payment_method.sql'; Name = 'تحديث طرق الدفع' },
        @{ File = 'database\08_partial_receipt.sql';     Name = 'الاستلام الجزئي' },
        @{ File = 'database\10_audit_fixes.sql';         Name = 'إصلاحات التدقيق' },
        @{ File = 'database\11_fix_dashboard_procedures.sql'; Name = 'إصلاح إجراءات لوحة التحكم' }
    )) {
        $path = Join-Path $script:Root $s.File
        if (-not (Test-Path -LiteralPath $path)) { Write-Warn "مش موجود: $($s.File) — اتخطى"; continue }
        Write-Info $s.Name
        try { Invoke-SqlFile $path $script:DbName @() }
        catch {
            if ($s.File -like '*02_schema*') { Stop-WithMessage 'فشل تجهيز الجداول' "$($_.Exception.Message)" 'اتأكد إن حسابك Administrator على الجهاز، وإن نسخة SQL Server 2019 أو أحدث.' }
            Write-Warn "$($s.File): $($_.Exception.Message)"
        }
    }

    $freshInstall = $true
    Write-Ok 'قاعدة البيانات جاهزة.'
}
else {
    Write-Ok "قاعدة $script:DbName موجودة."

    $hasInventory = $false
    try { if ($null -ne (Invoke-Scalar "SELECT OBJECT_ID(N'dbo.INVENTORY')" $script:DbName)) { $hasInventory = $true } } catch { }
    if (-not $hasInventory) {
        Stop-WithMessage 'قاعدة البيانات موجودة بس فاضية' `
            'ملف 02_schema.sql مش اتشغّل، يعني القاعدة ناقصة جداول.' `
            'افتح SSMS وامسح قاعدة SabraForSparePartsDatabase، وبعدين شغّل الملف ده تاني.'
    }
}

# -------------------------------------------------------------------------------------
#  3) البيانات التجريبية
# -------------------------------------------------------------------------------------
Write-Step 3 'البيانات التجريبية...'

$dataScript = Join-Path $script:Root 'database\30_demo_database.sql'

if ($SkipData) {
    Write-Info 'اتخطّت (اختارت -SkipData).'
}
elseif (-not (Test-Path -LiteralPath $dataScript)) {
    Write-Warn 'ملف database\30_demo_database.sql مش موجود — مفيش بيانات تجريبية هتتولد.'
}
else {
    # (H1) بوابة المسح. 30_demo_database.sql بيمسح كل البيانات التجارية (فواتير، مخزون،
    # عملاء، موردين، خزنة...)، وقبل كده البوابة كانت بتعدّ الفواتير بس: محل عنده مخزون
    # وعملاء وموردين ومفيش فاتورة لسه كان بيتفرمش. دلوقتي أي صف في أي جدول من الأربعة
    # بيمنع المسح، ومفيش مسح إلا بالسويتش -ForceDemoData.
    $businessTables = @(
        @{ Table = 'INVENTORY';      Label = 'أصناف المخزون' },
        @{ Table = 'CUSTOMERS';      Label = 'العملاء' },
        @{ Table = 'SUPPLIERS';      Label = 'الموردين' },
        @{ Table = 'SALES_INVOICES'; Label = 'الفواتير' }
    )

    $usedTables = @()
    foreach ($t in $businessTables) {
        $c = 0
        try { $c = [int](Invoke-Scalar "SELECT COUNT(*) FROM dbo.$($t.Table)" $script:DbName) } catch { $c = 0 }
        if ($c -gt 0) { $usedTables += "$($t.Label): $c" }
    }

    $canSeed = $true
    if ($usedTables.Count -gt 0) {
        if (-not $ForceDemoData) {
            Write-Info ('في بيانات موجودة بالفعل (' + ($usedTables -join '، ') + ') — مش هلمسها.')
            Write-Info 'لو عايز تمسحها وتولّد بيانات تجريبية بدالها، شغّل: setup-and-run.cmd -ForceDemoData'
            $canSeed = $false
        }
        else {
            Write-Warn ('-ForceDemoData: هيتمسح ' + ($usedTables -join '، ') + ' وكل البيانات التجارية، ويتولّد غيرها.')
        }
    }

    if ($canSeed) {
        Write-Info "بنولّد بيانات تجريبية (حجم $Scale) — ممكن تاخد من نص دقيقة لخمس دقايق..."

        # تمرير الحجم من غير تعديل الملف الأصلي
        $original = [System.IO.File]::ReadAllText($dataScript, [System.Text.Encoding]::UTF8)
        $patched  = $original -replace '(?m)^DECLARE @Scale(\s+)INT(\s+)=\s*\d+;', "DECLARE @Scale`$1INT`$2= $Scale;"
        $temp = Join-Path $env:TEMP 'sabra-demo-data.sql'
        [System.IO.File]::WriteAllText($temp, $patched, (New-Object -TypeName System.Text.UTF8Encoding -ArgumentList $true))

        try {
            Invoke-SqlFile $temp $script:DbName @()
            Write-Ok 'البيانات التجريبية اتولدت.'
        }
        catch {
            Write-Warn "توليد البيانات ماحصلش: $($_.Exception.Message)"
            Write-Info 'البرنامج هيفتح عادي بس الشاشات هتبقى فاضية. تقدر تشغّل السكريبت يدوي من SSMS.'
        }
        finally { Remove-Item -LiteralPath $temp -Force -ErrorAction SilentlyContinue }
    }
}

# -------------------------------------------------------------------------------------
#  4) إعدادات الاتصال
# -------------------------------------------------------------------------------------
Write-Step 4 'إعدادات اتصال البرنامج...'

$settingsDir  = Join-Path $env:LOCALAPPDATA 'SabraForSpareParts'
$settingsFile = Join-Path $settingsDir 'appsettings.json'

if (Test-Path -LiteralPath $settingsFile) {
    Write-Info "في إعدادات محفوظة بالفعل: $settingsFile"
    Write-Info 'مش هغيّرها. لو البرنامج مش بيتصل، امسح الملف ده وأعد تشغيل setup-and-run.'
}
else {
    $cs = "Server=$($script:Instance);Database=$($script:DbName);Integrated Security=True;TrustServerCertificate=True;Encrypt=False;"
    $json = "{`r`n  `"ConnectionStrings`": {`r`n    `"Sabra`": `"$cs`"`r`n  }`r`n}"
    try {
        if (-not (Test-Path -LiteralPath $settingsDir)) { New-Item -ItemType Directory -Path $settingsDir -Force | Out-Null }
        [System.IO.File]::WriteAllText($settingsFile, $json, (New-Object -TypeName System.Text.UTF8Encoding -ArgumentList $false))
        Write-Ok "البرنامج هيشتغل على $($script:Instance)"
    }
    catch { Write-Warn "مش قادر أكتب ملف الإعدادات: $($_.Exception.Message)" }
}

# -------------------------------------------------------------------------------------
#  5) البناء
# -------------------------------------------------------------------------------------
Write-Step 5 'بناء المشروع...'

$exe = $null

if ($NoBuild) {
    Write-Info 'اتخطى (اختارت -NoBuild).'
}
else {
    $sln = @(Get-ChildItem -Path $script:Root -Filter '*.sln' -File -ErrorAction SilentlyContinue) | Select-Object -First 1
    if (-not $sln) {
        Stop-WithMessage 'ملف المشروع مش موجود' "مفيش ملف .sln في $script:Root" 'اتأكد إن setup-and-run في نفس مجلد SabraForSpareParts.sln (جذر المشروع).'
    }

    $dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
    if (-not $dotnet) {
        Stop-WithMessage '.NET SDK مش متثبت' 'البرنامج محتاج .NET 8 SDK عشان يتبني.' 'نزّل .NET 8 SDK من dotnet.microsoft.com/download/dotnet/8.0 وثبّته، وبعدين شغّل الملف ده تاني.'
    }

    Write-Info "بني: $($sln.Name)"
    $prev = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    $buildLog  = & dotnet build $sln.FullName -c Release --nologo 2>&1
    $buildExit = $LASTEXITCODE
    $ErrorActionPreference = $prev

    if ($buildExit -ne 0) {
        $errors = @($buildLog | Where-Object { "$_" -match 'error' } | Select-Object -First 8)
        Write-Fail 'البناء فشل.'
        foreach ($e in $errors) { Write-Host "        $e" -ForegroundColor DarkYellow }
        Stop-WithMessage 'المشروع مابنيش' 'فيه أخطاء في الكود (فوق).' 'لو المشروع جاله تعديل، ابعت الأخطاء دي للمطور. لو مفيش تعديل، شغّل dotnet --info وشوف نسخة الـ SDK.'
    }
    Write-Ok 'البناء نجح.'
}

# -------------------------------------------------------------------------------------
#  6) التشغيل
# -------------------------------------------------------------------------------------
Write-Step 6 'بنشغّل البرنامج...'

$exe = @(Get-ChildItem -Path $script:Root -Recurse -Filter 'SabraForSpareParts.exe' -File -ErrorAction SilentlyContinue |
         Where-Object { $_.FullName -match '\\bin\\' } |
         Sort-Object LastWriteTime -Descending) | Select-Object -First 1

if (-not $exe) {
    Stop-WithMessage 'ملف التشغيل مش موجود' 'البناء قال نجح بس مفيش exe.' 'شغّل من موجه الأوامر: dotnet run --project SabraForSpareParts'
}

try {
    Start-Process -FilePath $exe.FullName -WorkingDirectory $exe.DirectoryName
    Write-Ok "اتشغّل: $($exe.FullName)"
}
catch {
    Stop-WithMessage 'مش قادر أشغّل البرنامج' $_.Exception.Message 'افتح الملف يدوي من المسار اللي فوق.'
}

# -------------------------------------------------------------------------------------
#  الخلاصة
# -------------------------------------------------------------------------------------
Write-Head 'خلصنا'

Write-Host '  الدخول:' -ForegroundColor White
Write-Host '    اسم المستخدم: admin' -ForegroundColor Gray
Write-Host '    كلمة المرور : Sabra@2026' -ForegroundColor Gray
Write-Host ''
Write-Host '  غيّر كلمة المرور من شاشة المستخدمين أول ما تدخل.' -ForegroundColor Yellow

if ($freshInstall) {
    Write-Host ''
    Write-Host '  الداتابيز دي جديدة. لو الشاشات فاضية، يعني البيانات التجريبية ماحصلتش —' -ForegroundColor Gray
    Write-Host '  شغّل database\30_demo_database.sql من SSMS.' -ForegroundColor Gray
}

if ($script:Warnings.Count -gt 0) {
    Write-Host ''
    Write-Host '  تحذيرات (البرنامج شغال عادي):' -ForegroundColor Yellow
    foreach ($w in $script:Warnings) { Write-Host "    - $w" -ForegroundColor DarkYellow }
}

Write-Host ''
if (-not $NoPause) { Read-Host '  اضغط Enter عشان تقفل النافذة' | Out-Null }
