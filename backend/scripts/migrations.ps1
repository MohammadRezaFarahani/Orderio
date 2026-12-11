<#
.SYNOPSIS
  Manage EF Core migrations for both database providers at once.

.EXAMPLE
  ./scripts/migrations.ps1 add -Name AddProducts            # creates the migration for SQL Server AND PostgreSQL
  ./scripts/migrations.ps1 remove                           # removes the last migration of both
  ./scripts/migrations.ps1 script -Provider PostgreSql      # writes an idempotent SQL script to ./artifacts
  ./scripts/migrations.ps1 update -Provider SqlServer       # applies migrations to the configured database
#>
param(
    [Parameter(Mandatory, Position = 0)][ValidateSet('add', 'remove', 'script', 'update')][string]$Action,
    [string]$Name,
    [ValidateSet('SqlServer', 'PostgreSql', 'All')][string]$Provider = 'All',
    [string]$Context = 'UsersDbContext',
    [string]$OutputDir = 'Users'
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
    if ($Action -eq 'add' -and -not $Name) { throw "-Name is required for 'add'." }
    if ($Action -eq 'update' -and $Provider -eq 'All') { throw "'update' needs an explicit -Provider (it touches a real database)." }

    $providers = if ($Provider -eq 'All') { @('SqlServer', 'PostgreSql') } else { @($Provider) }
    $env:ASPNETCORE_ENVIRONMENT = 'Development'

    foreach ($p in $providers) {
        Write-Host "==> $Action [$p]" -ForegroundColor Cyan
        # The API picks the provider (and thus the migrations assembly) from this setting.
        $env:Database__Provider = $p
        $common = @('--project', "src/Migrations/Admin.Migrations.$p", '--startup-project', 'src/Host/Admin.Api', '--context', $Context)

        switch ($Action) {
            'add'    { dotnet dotnet-ef migrations add $Name @common --output-dir $OutputDir }
            'remove' { dotnet dotnet-ef migrations remove @common }
            'update' { dotnet dotnet-ef database update @common }
            'script' {
                New-Item -ItemType Directory -Force -Path artifacts | Out-Null
                dotnet dotnet-ef migrations script --idempotent @common -o "artifacts/$Context.$p.sql"
            }
        }
        if ($LASTEXITCODE -ne 0) { throw "dotnet ef failed for $p" }
    }
}
finally {
    Remove-Item Env:\Database__Provider -ErrorAction SilentlyContinue
    Pop-Location
}
