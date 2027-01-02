param(
    [string]$Server = 'localhost\SQL2025DEV',
    [string]$RepositoryRoot = (Split-Path $PSScriptRoot -Parent)
)

$ErrorActionPreference = 'Stop'
$runId = Get-Date -Format 'yyyyMMdd_HHmmss'
$prefix = 'HotelBookingDB_T03_'
$names = [ordered]@{
    Fresh = "${prefix}${runId}_Fresh"
    Empty = "${prefix}${runId}_Empty"
    Legacy = "${prefix}${runId}_Legacy"
    Upgrade = "${prefix}${runId}_Upgrade"
    Failure = "${prefix}${runId}_Failure"
    Concurrent = "${prefix}${runId}_Concurrent"
    Drift = "${prefix}${runId}_Drift"
}
$root = [IO.Path]::GetFullPath($RepositoryRoot)
$schemaPath = Join-Path $root 'database/schema.sql'
$seedPath = Join-Path $root 'database/seed.sql'
$migrationsPath = Join-Path $root 'database/migrations/versioned'
$migrationDll = Join-Path $root 'src/HotelBookingManagement.Migrations/bin/Debug/net10.0-windows/HotelBookingManagement.Migrations.dll'
$sqlcmd = (Get-Command sqlcmd -ErrorAction Stop).Source
$previousConnectionString = $env:HOTELBOOKING_CONNECTION_STRING

function Assert-TestDatabaseName([string]$Name) {
    if ($Name -notmatch '^HotelBookingDB_T03_[A-Za-z0-9_]+$') {
        throw "Refusing to access a database outside the T03 test namespace: $Name"
    }
}

function Invoke-Sql([string]$Database, [string]$Query, [switch]$AllowFailure) {
    if ($Database -and $Database -ne 'master') {
        Assert-TestDatabaseName $Database
        $Query = "IF DB_NAME() <> N'$Database' THROW 51000, 'T03 database context mismatch.', 1; " + $Query
    }
    $args = @('-S', $Server, '-E', '-b', '-r', '1', '-f', '65001', '-W', '-w', '65535', '-h', '-1')
    if ($Database) { $args += @('-d', $Database) }
    $args += @('-Q', $Query)
    $output = & $sqlcmd @args 2>&1
    $code = $LASTEXITCODE
    if ($code -ne 0 -and -not $AllowFailure) {
        throw "sqlcmd failed for [$Database] with exit $code. $($output -join [Environment]::NewLine)"
    }
    [pscustomobject]@{ ExitCode = $code; Output = ($output -join [Environment]::NewLine) }
}

function Get-Scalar([string]$Database, [string]$Query) {
    $result = Invoke-Sql $Database ("SET NOCOUNT ON;`n" + $Query)
    ($result.Output -split "`r?`n" | Where-Object { $_.Trim() } | Select-Object -Last 1).Trim()
}

function Assert-Check([bool]$Passed, [string]$Message) {
    if (-not $Passed) { throw "T03 check failed: $Message" }
    Write-Host "PASS $Message"
}

function Remove-TemporaryRoot([string]$Path) {
    $target = [IO.Path]::GetFullPath($Path)
    $temp = [IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd([IO.Path]::DirectorySeparatorChar) + [IO.Path]::DirectorySeparatorChar
    if (-not $target.StartsWith($temp, [StringComparison]::OrdinalIgnoreCase) -or
        (Split-Path $target -Leaf) -notlike "T03*$runId*") {
        throw "Refusing recursive removal of unexpected temporary path: $target"
    }
    Remove-Item -LiteralPath $target -Recurse -Force
}

function New-TestDatabase([string]$Name) {
    Assert-TestDatabaseName $Name
    Invoke-Sql 'master' "IF DB_ID(N'$Name') IS NOT NULL THROW 51000, 'T03 DB exists. Inspect it before retrying.', 1; CREATE DATABASE [$Name];" | Out-Null
}

function Invoke-Migration([string]$Database, [string]$Mode, [string]$MigrationRoot = $root, [switch]$Demo) {
    Assert-TestDatabaseName $Database
    if (-not (Test-Path $migrationDll)) { throw "Build migration runner first: $migrationDll" }
    $env:HOTELBOOKING_CONNECTION_STRING = "Server=$Server;Database=$Database;Integrated Security=True;TrustServerCertificate=True;"
    $arguments = @($migrationDll, '--database', $Database, '--mode', $Mode, '--root', $MigrationRoot)
    if ($Demo) { $arguments += '--demo' }
    $output = & dotnet @arguments 2>&1
    [pscustomobject]@{ ExitCode = $LASTEXITCODE; Output = ($output -join [Environment]::NewLine) }
}

function Get-SqlBody([string]$Path, [string]$Kind) {
    $text = [IO.File]::ReadAllText($Path)
    if ($Kind -eq 'schema') {
        $header = '(?is)\A\s*--[^\r\n]*\r?\nif not exists\s*\(select name from sys\.databases where name = N''HotelBookingDB''\)\s*begin\s*create database HotelBookingDB;\s*end\s*go\s*--[^\r\n]*\r?\nuse HotelBookingDB;\s*go\s*'
    } else {
        $header = '(?is)\A\s*--[^\r\n]*\r?\n\s*use HotelBookingDB;\s*go\s*'
    }
    if (-not [regex]::IsMatch($text, $header)) { throw "Unexpected SQL header in $Path" }
    $body = [regex]::Replace($text, $header, '', 1)
    if ($body -match '(?im)^\s*(use\s+|create\s+database\s+|:connect\b|:r\b)') {
        throw "Unexpected context-changing statement in $Path"
    }
    $body
}

function Invoke-ContextFreeSql([string]$Database, [string]$Path, [string]$Kind) {
    $temp = Join-Path ([IO.Path]::GetTempPath()) ("T03_{0}_{1}.sql" -f $runId, [Guid]::NewGuid().ToString('N'))
    try {
        [IO.File]::WriteAllText($temp, (Get-SqlBody $Path $Kind), [Text.UTF8Encoding]::new($true))
        $check = Get-Scalar $Database 'SELECT DB_NAME();'
        Assert-Check ($check -eq $Database) "fixture SQL is scoped to $Database"
        $output = & $sqlcmd -S $Server -E -b -r 1 -f 65001 -d $Database -i $temp 2>&1
        if ($LASTEXITCODE -ne 0) { throw "Fixture SQL failed: $($output -join [Environment]::NewLine)" }
    } finally {
        Remove-Item -LiteralPath $temp -Force -ErrorAction SilentlyContinue
    }
}

function Get-Fingerprint([string]$Database) {
    $query = @'
SET NOCOUNT ON;
SELECT CONVERT(nvarchar(4000),(SELECT
  (SELECT COUNT_BIG(*) FROM dbo.Users) AS Users,
  (SELECT COUNT_BIG(*) FROM dbo.RoomTypes) AS RoomTypes,
  (SELECT COUNT_BIG(*) FROM dbo.Rooms) AS Rooms,
  (SELECT COUNT_BIG(*) FROM dbo.Customers) AS Customers,
  (SELECT COUNT_BIG(*) FROM dbo.Bookings) AS Bookings,
  (SELECT COUNT_BIG(*) FROM dbo.BookingDetails) AS BookingDetails,
  (SELECT COUNT_BIG(*) FROM dbo.Payments) AS Payments,
  (SELECT COALESCE(SUM(Amount),0) FROM dbo.Payments WHERE Status='COMPLETED') AS CompletedAmount,
  (SELECT COALESCE(SUM(Amount),0) FROM dbo.Payments WHERE Status='REFUNDED') AS RefundedAmount,
  (SELECT CHECKSUM_AGG(BINARY_CHECKSUM(UserId,Username,PasswordHash,Role,IsActive)) FROM dbo.Users) AS UsersHash,
  (SELECT CHECKSUM_AGG(BINARY_CHECKSUM(CustomerId,Phone,IdentityNumber)) FROM dbo.Customers) AS CustomersHash,
  (SELECT CHECKSUM_AGG(BINARY_CHECKSUM(BookingId,CustomerId,CheckInDate,CheckOutDate,Status,TotalAmount,CreatedBy)) FROM dbo.Bookings) AS BookingsHash,
  (SELECT CHECKSUM_AGG(BINARY_CHECKSUM(PaymentId,BookingId,Amount,PaymentMethod,PaymentDate,Status)) FROM dbo.Payments) AS PaymentsHash,
  CONVERT(varchar(64),HASHBYTES('SHA2_256',CONVERT(varbinary(max),(SELECT UserId,Username,PasswordHash,FullName,Role,IsActive FROM dbo.Users ORDER BY UserId FOR JSON PATH))),2) AS UsersSha256,
  CONVERT(varchar(64),HASHBYTES('SHA2_256',CONVERT(varbinary(max),(SELECT RoomTypeId,Name,Capacity,PricePerNight,Description FROM dbo.RoomTypes ORDER BY RoomTypeId FOR JSON PATH))),2) AS RoomTypesSha256,
  CONVERT(varchar(64),HASHBYTES('SHA2_256',CONVERT(varbinary(max),(SELECT RoomId,RoomNumber,RoomTypeId,Floor,Status,Description,StatusNote FROM dbo.Rooms ORDER BY RoomId FOR JSON PATH))),2) AS RoomsSha256,
  CONVERT(varchar(64),HASHBYTES('SHA2_256',CONVERT(varbinary(max),(SELECT CustomerId,FullName,Phone,Email,IdentityNumber,Address,DateOfBirth FROM dbo.Customers ORDER BY CustomerId FOR JSON PATH))),2) AS CustomersSha256,
  CONVERT(varchar(64),HASHBYTES('SHA2_256',CONVERT(varbinary(max),(SELECT BookingId,CustomerId,BookingDate,CheckInDate,CheckOutDate,ActualCheckInAt,ActualCheckOutAt,Status,TotalAmount,CreatedBy FROM dbo.Bookings ORDER BY BookingId FOR JSON PATH))),2) AS BookingsSha256,
  CONVERT(varchar(64),HASHBYTES('SHA2_256',CONVERT(varbinary(max),(SELECT BookingDetailId,BookingId,RoomId,PricePerNight,NumberOfNights,Subtotal FROM dbo.BookingDetails ORDER BY BookingDetailId FOR JSON PATH))),2) AS BookingDetailsSha256,
  CONVERT(varchar(64),HASHBYTES('SHA2_256',CONVERT(varbinary(max),(SELECT PaymentId,BookingId,Amount,PaymentMethod,PaymentDate,Status FROM dbo.Payments ORDER BY PaymentId FOR JSON PATH))),2) AS PaymentsSha256,
  CONVERT(varchar(64),HASHBYTES('SHA2_256',CONCAT((SELECT UserId,CreatedAt FROM dbo.Users ORDER BY UserId FOR JSON PATH),(SELECT CustomerId,CreatedAt FROM dbo.Customers ORDER BY CustomerId FOR JSON PATH),(SELECT BookingId,CreatedAt FROM dbo.Bookings ORDER BY BookingId FOR JSON PATH))),2) AS CreatedTimesSha256
FOR JSON PATH, WITHOUT_ARRAY_WRAPPER));
'@
    $json = Get-Scalar $Database $query
    $json | ConvertFrom-Json
}

function Get-SchemaFingerprint([string]$Database, [switch]$LegacyOnly) {
    $query = @'
SET NOCOUNT ON;
SELECT CONVERT(nvarchar(4000),(SELECT
 CONVERT(varchar(64),HASHBYTES('SHA2_256',CONVERT(varbinary(max),(SELECT s.name AS [schema],t.name AS [table],c.column_id,c.name AS [column],ty.name AS [type],c.max_length,c.precision,c.scale,c.is_nullable
  FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id JOIN sys.columns c ON c.object_id=t.object_id JOIN sys.types ty ON ty.user_type_id=c.user_type_id
  WHERE t.is_ms_shipped=0 AND t.name <> 'SchemaVersions'
    AND (__LEGACY_ONLY__=0 OR NOT (t.name='Users' AND c.name IN ('AuthVersion','UpdatedAt')))
  ORDER BY s.name,t.name,c.column_id FOR JSON PATH))),2) AS ColumnsHash,
 CONVERT(varchar(64),HASHBYTES('SHA2_256',CONVERT(varbinary(max),(SELECT t.name AS [table],i.name AS [index],i.is_unique,ic.key_ordinal,c.name AS [column]
  FROM sys.indexes i JOIN sys.tables t ON t.object_id=i.object_id JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
  WHERE t.is_ms_shipped=0 AND t.name <> 'SchemaVersions' AND i.index_id>0 ORDER BY t.name,i.name,ic.key_ordinal FOR JSON PATH))),2) AS IndexesHash,
 CONVERT(varchar(64),HASHBYTES('SHA2_256',CONVERT(varbinary(max),(SELECT Name,Kind,Details FROM (
  SELECT cc.name AS Name,'CHECK' AS Kind,cc.definition AS Details FROM sys.check_constraints cc JOIN sys.tables t ON t.object_id=cc.parent_object_id WHERE t.name<>'SchemaVersions'
    AND (__LEGACY_ONLY__=0 OR NOT (t.name='Users' AND cc.name='CK_Users_AuthVersion'))
  UNION ALL SELECT fk.name,'FOREIGN_KEY',CONCAT(fk.delete_referential_action_desc,'|',fk.update_referential_action_desc) FROM sys.foreign_keys fk JOIN sys.tables t ON t.object_id=fk.parent_object_id WHERE t.name<>'SchemaVersions'
  UNION ALL SELECT kc.name,'KEY',CONCAT(kc.type_desc,'|',i.is_unique) FROM sys.key_constraints kc JOIN sys.tables t ON t.object_id=kc.parent_object_id JOIN sys.indexes i ON i.object_id=kc.parent_object_id AND i.index_id=kc.unique_index_id WHERE t.name<>'SchemaVersions'
  UNION ALL SELECT dc.name,'DEFAULT',dc.definition FROM sys.default_constraints dc JOIN sys.tables t ON t.object_id=dc.parent_object_id WHERE t.name<>'SchemaVersions'
    AND (__LEGACY_ONLY__=0 OR NOT (t.name='Users' AND dc.name='DF_Users_AuthVersion'))
 ) AS ConstraintDetails ORDER BY Name,Kind FOR JSON PATH))),2) AS ConstraintsHash
FOR JSON PATH, WITHOUT_ARRAY_WRAPPER));
'@
    $query = $query.Replace('__LEGACY_ONLY__', $(if ($LegacyOnly) { '1' } else { '0' }))
    Get-Scalar $Database $query | ConvertFrom-Json
}

if (-not (Test-Path $schemaPath) -or -not (Test-Path $seedPath)) { throw "Invalid repository root: $root" }
if (-not (Test-Path $migrationsPath)) { throw "Migration scripts not found: $migrationsPath" }
try {
foreach ($name in $names.Values) {
    Assert-TestDatabaseName $name
    $exists = Get-Scalar 'master' "SELECT CASE WHEN DB_ID(N'$name') IS NULL THEN '0' ELSE '1' END;"
    Assert-Check ($exists -eq '0') "database name is available: $name"
}

Write-Host "T03 run $runId on $Server"
Write-Host "Dedicated databases: $($names.Values -join ', ')"
Write-Host 'Databases and backup are retained for owner review.'

# Fresh install and idempotent replay.
$fresh = $names.Fresh
New-TestDatabase $fresh
$freshResult = Invoke-Migration $fresh 'install' $root -Demo
Assert-Check ($freshResult.ExitCode -eq 0) "fresh install succeeds: $($freshResult.Output)"
$freshReplay = Invoke-Migration $fresh 'upgrade' $root
Assert-Check ($freshReplay.ExitCode -eq 0) 'migration replay against fresh install is safe'
$freshStatus = Invoke-Migration $fresh 'status' $root
Assert-Check ($freshStatus.ExitCode -eq 0) "fresh status succeeds: $($freshStatus.Output)"
$freshFingerprint = Get-Fingerprint $fresh
Assert-Check ($freshFingerprint.Users -gt 0 -and $freshFingerprint.Payments -gt 0) 'explicit demo install contains seeded test data'
$env:HOTELBOOKING_CONNECTION_STRING = "Server=$Server;Database=$fresh;Integrated Security=True;TrustServerCertificate=True;"
$appProject = Join-Path $root 'tests/HotelBookingManagement.Smoke/HotelBookingManagement.Smoke.csproj'
$appProbe = & dotnet run --project $appProject --no-build -- --connection-only --database $fresh 2>&1
Assert-Check ($LASTEXITCODE -eq 0) "application reads the seeded Manager account against fresh demo database: $($appProbe -join [Environment]::NewLine)"
$configRoot = Join-Path ([IO.Path]::GetTempPath()) "T03_Config_$runId"
New-Item -ItemType Directory -Path $configRoot -ErrorAction Stop | Out-Null
$configPath = Join-Path $configRoot 'hotelbooking.local.json'
$envConnectionBeforeProbe = $env:HOTELBOOKING_CONNECTION_STRING
$configFileBeforeProbe = $env:HOTELBOOKING_CONFIG_FILE
try {
    @{ ConnectionString = "Server=$Server;Database=$fresh;Integrated Security=True;TrustServerCertificate=True;" } |
        ConvertTo-Json | Set-Content -LiteralPath $configPath -Encoding utf8
    $env:HOTELBOOKING_CONNECTION_STRING = $null
    $env:HOTELBOOKING_CONFIG_FILE = $configPath
    $fileProbe = & dotnet run --project $appProject --no-build -- --connection-only --database $fresh 2>&1
    Assert-Check ($LASTEXITCODE -eq 0) "application connects through JSON configuration: $($fileProbe -join [Environment]::NewLine)"
} finally {
    $env:HOTELBOOKING_CONNECTION_STRING = $envConnectionBeforeProbe
    $env:HOTELBOOKING_CONFIG_FILE = $configFileBeforeProbe
    Remove-TemporaryRoot $configRoot
}
$empty = $names.Empty
New-TestDatabase $empty
$emptyInstall = Invoke-Migration $empty 'install' $root
Assert-Check ($emptyInstall.ExitCode -eq 0) 'fresh install without --demo succeeds'
$emptyCount = Get-Scalar $empty 'SELECT COUNT(*) FROM dbo.Users;'
Assert-Check ($emptyCount -eq '0') 'fresh install without --demo leaves business tables empty'

# Build and seed a disposable v1.0.4 fixture, capture before values, then back up and restore it.
$legacy = $names.Legacy
New-TestDatabase $legacy
Invoke-ContextFreeSql $legacy $schemaPath 'schema'
Invoke-ContextFreeSql $legacy $seedPath 'seed'
$before = Get-Fingerprint $legacy
$backupFolder = Get-Scalar 'master' "SELECT CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS nvarchar(4000));"
if (-not $backupFolder -or $backupFolder -eq 'NULL') {
    $masterFile = Get-Scalar 'master' "SELECT physical_name FROM sys.master_files WHERE database_id=DB_ID('master') AND file_id=1;"
    $backupFolder = Split-Path $masterFile -Parent
}
$backupPath = Join-Path $backupFolder "T03_$runId.bak"
Invoke-Sql $legacy "BACKUP DATABASE [$legacy] TO DISK=N'$backupPath' WITH INIT,COPY_ONLY;" | Out-Null
$verifyBackup = Invoke-Sql $legacy "RESTORE VERIFYONLY FROM DISK=N'$backupPath';"
Assert-Check ($verifyBackup.ExitCode -eq 0) 'disposable v1.0.4 backup verifies successfully'
$fileRows = Invoke-Sql $legacy "RESTORE FILELISTONLY FROM DISK=N'$backupPath';"
$logicalFiles = @(Get-Scalar $legacy 'SELECT name FROM sys.database_files ORDER BY file_id FOR JSON PATH;' | ConvertFrom-Json)
if ($logicalFiles.Count -lt 2) { throw "Could not read legacy logical file names. Backup retained at $backupPath. $($fileRows.Output)" }
$logicalData = $logicalFiles[0].name
$logicalLog = $logicalFiles[1].name
$upgrade = $names.Upgrade
$masterFile = Get-Scalar 'master' "SELECT physical_name FROM sys.master_files WHERE database_id=DB_ID('master') AND file_id=1;"
$dataFolder = Split-Path $masterFile -Parent
$dataPath = Join-Path $dataFolder "$upgrade.mdf"
$logPath = Join-Path $dataFolder "${upgrade}_log.ldf"
Invoke-Sql 'master' "IF DB_ID(N'$upgrade') IS NOT NULL THROW 51002,'Upgrade DB exists.',1; RESTORE DATABASE [$upgrade] FROM DISK=N'$backupPath' WITH MOVE N'$logicalData' TO N'$dataPath',MOVE N'$logicalLog' TO N'$logPath',RECOVERY;" | Out-Null
$restored = Get-Fingerprint $upgrade
Assert-Check (($before | ConvertTo-Json -Compress) -eq ($restored | ConvertTo-Json -Compress)) 'backup and restore preserve legacy business rows'

$beforeSchema = Get-SchemaFingerprint $upgrade
$upgradeResult = Invoke-Migration $upgrade 'upgrade' $root
Assert-Check ($upgradeResult.ExitCode -eq 0) "v1.0.4 upgrade succeeds: $($upgradeResult.Output)"
$after = Get-Fingerprint $upgrade
$afterSchema = Get-SchemaFingerprint $upgrade
$afterLegacySchema = Get-SchemaFingerprint $upgrade -LegacyOnly
Assert-Check ($beforeSchema.ColumnsHash -eq $afterLegacySchema.ColumnsHash -and $beforeSchema.IndexesHash -eq $afterLegacySchema.IndexesHash) 'upgrade preserves legacy columns and indexes'
Assert-Check ($beforeSchema.ConstraintsHash -eq $afterLegacySchema.ConstraintsHash) 'upgrade preserves legacy key, check, foreign key and default constraints'
$securityDefaults = Get-Scalar $upgrade "SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.Users WHERE AuthVersion<>0 OR UpdatedAt IS NOT NULL) THEN 'INVALID' ELSE 'VALID' END;"
Assert-Check ($securityDefaults -eq 'VALID') 'T05 adopts legacy user accounts with initial AuthVersion and unknown UpdatedAt'
Assert-Check ($before.Bookings -eq $after.Bookings -and $before.BookingsHash -eq $after.BookingsHash) 'upgrade keeps booking IDs, status and values'
Assert-Check ($before.Payments -eq $after.Payments -and $before.PaymentsHash -eq $after.PaymentsHash) 'upgrade keeps payment IDs, status, date and amounts'
Assert-Check ($before.CompletedAmount -eq $after.CompletedAmount -and $before.RefundedAmount -eq $after.RefundedAmount) 'upgrade preserves completed and refunded totals'
Assert-Check (($before | ConvertTo-Json -Compress) -eq ($after | ConvertTo-Json -Compress)) 'upgrade preserves all seven business tables and generated historical timestamps'
$legacyRefundCheck = Get-Scalar $upgrade "SELECT CASE WHEN OBJECT_ID(N'dbo.Refunds',N'U') IS NULL AND COL_LENGTH('dbo.Payments','RefundedAt') IS NULL THEN 'LEGACY_UNCHANGED' ELSE 'UNEXPECTED_REFUND_BACKFILL' END;"
Assert-Check ($legacyRefundCheck -eq 'LEGACY_UNCHANGED') 'T03 does not invent a refund date or backfill future refund ledger'
$baselineRows = Get-Scalar $upgrade "SELECT COUNT(*) FROM dbo.SchemaVersions WHERE MigrationId IN ('BASELINE_V1_0_4','M003_001_SchemaVersions');"
Assert-Check ($baselineRows -eq '2') 'legacy upgrade records the baseline and schema ledger migration'
$env:HOTELBOOKING_CONNECTION_STRING = "Server=$Server;Database=$upgrade;Integrated Security=True;TrustServerCertificate=True;"
$upgradeProbe = & dotnet run --project $appProject --no-build -- --connection-only --database $upgrade 2>&1
Assert-Check ($LASTEXITCODE -eq 0) "application connects to upgraded legacy database: $($upgradeProbe -join [Environment]::NewLine)"
$replay = Invoke-Migration $upgrade 'upgrade' $root
Assert-Check ($replay.ExitCode -eq 0) 'upgrade replay is idempotent'
$freshSchema = Get-SchemaFingerprint $fresh
Assert-Check ($freshSchema.ColumnsHash -eq $afterSchema.ColumnsHash -and $freshSchema.IndexesHash -eq $afterSchema.IndexesHash -and $freshSchema.ConstraintsHash -eq $afterSchema.ConstraintsHash) 'fresh install and upgraded legacy business schemas match'
Assert-Check ($freshFingerprint.UsersSha256 -eq $after.UsersSha256 -and $freshFingerprint.RoomTypesSha256 -eq $after.RoomTypesSha256 -and $freshFingerprint.RoomsSha256 -eq $after.RoomsSha256 -and $freshFingerprint.CustomersSha256 -eq $after.CustomersSha256 -and $freshFingerprint.BookingsSha256 -eq $after.BookingsSha256 -and $freshFingerprint.BookingDetailsSha256 -eq $after.BookingDetailsSha256 -and $freshFingerprint.PaymentsSha256 -eq $after.PaymentsSha256) 'fresh demo and upgraded legacy business data match (generated timestamps excluded)'

# Checksum mismatch against a previously applied migration must fail.
$tempRoot = Join-Path ([IO.Path]::GetTempPath()) "T03_$runId"
$tempScripts = Join-Path $tempRoot 'database/migrations/versioned'
New-Item -ItemType Directory -Path $tempScripts -Force | Out-Null
Copy-Item $schemaPath (Join-Path $tempRoot 'database/schema.sql')
Copy-Item $seedPath (Join-Path $tempRoot 'database/seed.sql')
Get-ChildItem $migrationsPath -Filter '*.sql' | Copy-Item -Destination $tempScripts
$scriptToChange = Get-ChildItem $tempScripts -Filter '*.sql' | Sort-Object Name | Select-Object -Last 1
Add-Content -LiteralPath $scriptToChange.FullName -Value '-- intentionally changed checksum' -Encoding utf8
$checksum = Invoke-Migration $upgrade 'status' $tempRoot
Assert-Check ($checksum.ExitCode -ne 0) 'changed checksum is rejected'
Remove-TemporaryRoot $tempRoot

# Add an injected failure after the versioned baseline migration and verify full transaction rollback.
$failure = $names.Failure
New-TestDatabase $failure
$failureRoot = Join-Path ([IO.Path]::GetTempPath()) "T03_Failure_$runId"
$failureScripts = Join-Path $failureRoot 'database/migrations/versioned'
New-Item -ItemType Directory -Path $failureScripts -Force | Out-Null
Copy-Item $schemaPath (Join-Path $failureRoot 'database/schema.sql')
Copy-Item $seedPath (Join-Path $failureRoot 'database/seed.sql')
Get-ChildItem $migrationsPath -Filter '*.sql' | Copy-Item -Destination $failureScripts
@'
CREATE TABLE dbo.T03RollbackProbe(Id int NOT NULL);
GO
THROW 51003, 'Injected T03 rollback test failure.', 1;
'@ | Set-Content -LiteralPath (Join-Path $failureScripts 'M004_test_failure.sql') -Encoding utf8
$failedInstall = Invoke-Migration $failure 'install' $failureRoot
Assert-Check ($failedInstall.ExitCode -ne 0 -and $failedInstall.Output -match 'Injected T03 rollback test failure') 'injected migration error reaches caller'
$rollback = Get-Scalar $failure "SELECT CASE WHEN OBJECT_ID(N'dbo.Users',N'U') IS NULL AND OBJECT_ID(N'dbo.SchemaVersions',N'U') IS NULL AND OBJECT_ID(N'dbo.T03RollbackProbe',N'U') IS NULL THEN 'ROLLED_BACK' ELSE 'PARTIAL' END;"
Assert-Check ($rollback -eq 'ROLLED_BACK') 'injected failure rolls back install and version ledger'
Remove-TemporaryRoot $failureRoot

# A baseline with a drifted default constraint must be rejected before the ledger is created.
$drift = $names.Drift
New-TestDatabase $drift
Invoke-ContextFreeSql $drift $schemaPath 'schema'
Invoke-ContextFreeSql $drift $seedPath 'seed'
Invoke-Sql $drift "ALTER TABLE dbo.Payments DROP CONSTRAINT DF_Payments_Status; ALTER TABLE dbo.Payments ADD CONSTRAINT DF_Payments_Status DEFAULT ('REFUNDED') FOR Status;" | Out-Null
$env:HOTELBOOKING_CONNECTION_STRING = "Server=$Server;Database=$drift;Integrated Security=True;TrustServerCertificate=True;"
$driftResult = & dotnet $migrationDll --database $drift --mode upgrade --root $root 2>&1
Assert-Check ($LASTEXITCODE -ne 0 -and ($driftResult -join ' ') -match 'Baseline default definition mismatch') 'drifted payment default is rejected'
$driftLedger = Get-Scalar $drift "SELECT CASE WHEN OBJECT_ID(N'dbo.SchemaVersions',N'U') IS NULL THEN 'NO_LEDGER' ELSE 'LEDGER_CREATED' END;"
Assert-Check ($driftLedger -eq 'NO_LEDGER') 'baseline drift is refused before schema version adoption'

# The script validator rejects transaction control embedded on one line.
$unsafeRoot = Join-Path ([IO.Path]::GetTempPath()) "T03_Unsafe_$runId"
$unsafeScripts = Join-Path $unsafeRoot 'database/migrations/versioned'
New-Item -ItemType Directory -Path $unsafeScripts -Force | Out-Null
Copy-Item $schemaPath (Join-Path $unsafeRoot 'database/schema.sql')
Copy-Item $seedPath (Join-Path $unsafeRoot 'database/seed.sql')
Get-ChildItem $migrationsPath -Filter '*.sql' | Copy-Item -Destination $unsafeScripts
"CREATE TABLE dbo.T03UnsafeProbe(Id int); COMMIT TRANSACTION; THROW 51004, 'Unsafe SQL reached execution.', 1;" |
    Set-Content -LiteralPath (Join-Path $unsafeScripts 'M004_test_commit.sql') -Encoding utf8
$unsafe = Invoke-Migration $failure 'install' $unsafeRoot
Assert-Check ($unsafe.ExitCode -ne 0 -and $unsafe.Output -match 'transaction') 'inline transaction control is rejected during script validation'
$unsafeState = Get-Scalar $failure "SELECT CASE WHEN OBJECT_ID(N'dbo.Users',N'U') IS NULL AND OBJECT_ID(N'dbo.T03UnsafeProbe',N'U') IS NULL THEN 'UNCHANGED' ELSE 'CHANGED' END;"
Assert-Check ($unsafeState -eq 'UNCHANGED') 'unsafe transaction script makes no schema changes'
Remove-TemporaryRoot $unsafeRoot

# Safety guards use only the known T03 fixture. No connection to default or T01 is made.
$env:HOTELBOOKING_CONNECTION_STRING = "Server=$Server;Database=$fresh;Integrated Security=True;TrustServerCertificate=True;"
$wrongNameRejected = $false
try { Assert-TestDatabaseName 'HotelBookingDB' } catch { $wrongNameRejected = $true }
Assert-Check $wrongNameRejected 'fixture rejects the default database before any connection'
$mismatch = & dotnet $migrationDll --database HotelBookingDB --mode status --root $root 2>&1
Assert-Check ($LASTEXITCODE -ne 0) 'CLI rejects the connection/database mismatch without opening default DB'

$concurrent = $names.Concurrent
New-TestDatabase $concurrent
$env:HOTELBOOKING_CONNECTION_STRING = "Server=$Server;Database=$concurrent;Integrated Security=True;TrustServerCertificate=True;"
$stdout1 = Join-Path ([IO.Path]::GetTempPath()) "T03_${runId}_one.log"
$stderr1 = "$stdout1.err"
$stdout2 = Join-Path ([IO.Path]::GetTempPath()) "T03_${runId}_two.log"
$stderr2 = "$stdout2.err"
$arguments = "`"$migrationDll`" --database $concurrent --mode install --root `"$root`" --demo"
$first = Start-Process -FilePath 'dotnet' -ArgumentList $arguments -PassThru -NoNewWindow -RedirectStandardOutput $stdout1 -RedirectStandardError $stderr1
$second = Start-Process -FilePath 'dotnet' -ArgumentList $arguments -PassThru -NoNewWindow -RedirectStandardOutput $stdout2 -RedirectStandardError $stderr2
$first.WaitForExit()
$second.WaitForExit()
Assert-Check (($first.ExitCode -eq 0 -and $second.ExitCode -ne 0) -or ($first.ExitCode -ne 0 -and $second.ExitCode -eq 0)) 'concurrent install serializes callers and admits one install'
$ledgerCount = Get-Scalar $concurrent 'SELECT COUNT(*) FROM dbo.SchemaVersions;'
$expectedLedgerCount = 1 + @(Get-ChildItem $migrationsPath -Filter '*.sql').Count
Assert-Check ([int]$ledgerCount -eq $expectedLedgerCount) 'concurrent install writes one complete ledger without duplicate rows'
# A disposable, seeded concurrent fixture also verifies the startup version guard.
$originalChecksum = Get-Scalar $concurrent "SELECT ScriptChecksum FROM dbo.SchemaVersions WHERE MigrationId='M003_001_SchemaVersions';"
Assert-Check ($originalChecksum -match '^[0-9A-F]{64}$') 'migration ledger checksum is recorded'
Invoke-Sql $concurrent "UPDATE dbo.SchemaVersions SET ScriptChecksum=REPLICATE('0',64) WHERE MigrationId='M003_001_SchemaVersions';" | Out-Null
try {
    $guardOutput = & dotnet run --project $appProject --no-build -- --connection-only --database $concurrent 2>&1
    Assert-Check ($LASTEXITCODE -ne 0 -and ($guardOutput -join ' ') -match 'migration version is not compatible') 'application startup rejects a tampered version checksum'
} finally {
    Invoke-Sql $concurrent "UPDATE dbo.SchemaVersions SET ScriptChecksum='$originalChecksum' WHERE MigrationId='M003_001_SchemaVersions';" | Out-Null
}
Remove-Item @($stdout1, $stderr1, $stdout2, $stderr2) -Force -ErrorAction SilentlyContinue

Write-Host "T03 integration checks completed. Retained databases: $($names.Values -join ', ')"
Write-Host "Retained SQL backup: $backupPath"
Write-Host 'No automatic database cleanup is performed.'
} finally {
    $env:HOTELBOOKING_CONNECTION_STRING = $previousConnectionString
}
