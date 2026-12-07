function Get-ProjectRoot {
    $repositoryRoot = $PSScriptRoot
    while (-not (Test-Path (Join-Path $repositoryRoot 'Invoicing.slnx'))) {
        $parent = Split-Path $repositoryRoot -Parent
        if ($parent -eq $repositoryRoot) {
            throw 'Could not locate repository root.'
        }
        $repositoryRoot = $parent
    }
    $repositoryRoot
}

function Initialize-TestEnvironment {
    param([string]$ModulePath, [string]$ScriptPath)
    $repositoryRoot = Get-ProjectRoot
    if ($ModulePath) {
        $modulePath = Join-Path $repositoryRoot $ModulePath
        if (Test-Path $modulePath) {
            Import-Module $modulePath -Force -Global
        }
    }
    if($ScriptPath) {
        $scriptPath = Join-Path $repositoryRoot $ScriptPath
    }
    [PSCustomObject]@{
        RepositoryRoot = $repositoryRoot
        SettingsPath = Join-Path $repositoryRoot 'Tests\fixtures\settings.json'
        ScriptPath = $ScriptPath
        ModulePath = $ModulePath
    }
}

Export-ModuleMember -Function Get-ProjectRoot
Export-ModuleMember -Function Initialize-TestEnvironment