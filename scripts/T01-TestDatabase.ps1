param(
    [switch]$UseExisting,
    [switch]$Launch
)

$ErrorActionPreference = 'Stop'
$server = 'localhost\SQL2025DEV'
$database = 'HotelBookingDB_T01'
$root = Split-Path $PSScriptRoot -Parent
$connectionString = "Server=$server;Database=$database;Integrated Security=True;TrustServerCertificate=True;"

if (-not (Get-Command sqlcmd -ErrorAction SilentlyContinue)) { throw 'sqlcmd is required.' }

function Invoke-Sql {
    & sqlcmd -S $server -E -b -f 65001 @args
    if ($LASTEXITCODE -ne 0) { throw "sqlcmd failed (exit $LASTEXITCODE). No database was dropped; inspect the test database before retrying." }
}

if (-not $UseExisting) {
    # The repository scripts name the default database. Remove only their known
    # headers and refuse unexpected database context switches before executing.
    $schema = [IO.File]::ReadAllText((Join-Path $root 'database/schema.sql'))
    $seed = [IO.File]::ReadAllText((Join-Path $root 'database/seed.sql'))
    $schemaHeader = '(?is)\A\s*--[^\r\n]*\r?\nif not exists\s*\(select name from sys\.databases where name = N''HotelBookingDB''\)\s*begin\s*create database HotelBookingDB;\s*end\s*go\s*--[^\r\n]*\r?\nuse HotelBookingDB;\s*go\s*'
    $seedHeader = '(?is)\A\s*--[^\r\n]*\r?\n\s*use HotelBookingDB;\s*go\s*'
    if (-not [regex]::IsMatch($schema, $schemaHeader) -or -not [regex]::IsMatch($seed, $seedHeader)) { throw 'Unexpected SQL header; inspect schema and seed before using this script.' }
    $schema = [regex]::Replace($schema, $schemaHeader, '', 1)
    $seed = [regex]::Replace($seed, $seedHeader, '', 1)
    if (($schema + "`n" + $seed) -match '(?im)^\s*(use\s+|create\s+database\s+|:connect\b|:r\b)') { throw 'Unexpected database context command in SQL files.' }

    # Fail if the dedicated name already exists, including after a partial run.
    Invoke-Sql @('-d', 'master', '-Q', "IF DB_ID(N'HotelBookingDB_T01') IS NOT NULL THROW 50000, 'HotelBookingDB_T01 already exists. Use -UseExisting or inspect it manually.', 1; CREATE DATABASE [HotelBookingDB_T01];")
    $tempDir = Join-Path ([IO.Path]::GetTempPath()) ([Guid]::NewGuid().ToString())
    New-Item -ItemType Directory -Path $tempDir | Out-Null
    try {
        $encoding = New-Object System.Text.UTF8Encoding($true)
        foreach ($item in @(@('schema.sql', $schema), @('seed.sql', $seed))) {
            $path = Join-Path $tempDir $item[0]
            [IO.File]::WriteAllText($path, $item[1], $encoding)
            Invoke-Sql @('-d', $database, '-i', $path)
        }
    } finally {
        foreach ($name in @('schema.sql', 'seed.sql')) {
            $path = Join-Path $tempDir $name
            if (Test-Path -LiteralPath $path) { Remove-Item -LiteralPath $path -Force }
        }
        Remove-Item -LiteralPath $tempDir -Force
    }
    Write-Host "Created and seeded $database on $server."
} else {
    Invoke-Sql @('-d', 'master', '-Q', "IF DB_ID(N'HotelBookingDB_T01') IS NULL THROW 50000, 'HotelBookingDB_T01 does not exist.', 1;")
}

# Refuse to launch if creation stopped partway through. Keep these checks
# read-only so reusing a database never resets someone's test work.
Invoke-Sql @('-d', $database, '-Q', "IF DB_NAME() <> N'HotelBookingDB_T01' THROW 50000, 'Unexpected database context.', 1; IF OBJECT_ID(N'dbo.Users', N'U') IS NULL OR OBJECT_ID(N'dbo.RoomTypes', N'U') IS NULL OR OBJECT_ID(N'dbo.Rooms', N'U') IS NULL OR OBJECT_ID(N'dbo.Customers', N'U') IS NULL OR OBJECT_ID(N'dbo.Bookings', N'U') IS NULL OR OBJECT_ID(N'dbo.BookingDetails', N'U') IS NULL OR OBJECT_ID(N'dbo.Payments', N'U') IS NULL THROW 50000, 'Test database schema is incomplete.', 1;")
Invoke-Sql @('-d', $database, '-Q', "IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'admin') OR NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'receptionist') OR NOT EXISTS (SELECT 1 FROM dbo.RoomTypes) OR NOT EXISTS (SELECT 1 FROM dbo.Rooms) THROW 50000, 'Test database seed is incomplete.', 1;")

if ($Launch) {
    $previous = $env:HOTELBOOKING_CONNECTION_STRING
    try {
        $env:HOTELBOOKING_CONNECTION_STRING = $connectionString
        & dotnet run --project (Join-Path $root 'src/HotelBookingManagement/HotelBookingManagement.csproj')
        if ($LASTEXITCODE -ne 0) { throw "Application exited with code $LASTEXITCODE." }
    } finally {
        $env:HOTELBOOKING_CONNECTION_STRING = $previous
    }
} else {
    Write-Host 'Run with -UseExisting -Launch to start the app against the existing test database.'
}
