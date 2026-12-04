BeforeAll {
    $repositoryRoot = $PSScriptRoot
    while (-not (Test-Path (Join-Path $repositoryRoot 'Invoicing.slnx'))) {
        $parent = Split-Path $repositoryRoot -Parent
        if ($parent -eq $repositoryRoot) {
            throw 'Could not locate repository root.'
        }
        $repositoryRoot = $parent
    }
    $settingsPath = Join-Path $repositoryRoot 'Tests\fixtures\settings.json'
    $modulePath = Join-Path $repositoryRoot 'Cli\Scripts\TenantSettings.psm1'
    if (Test-Path $modulePath) {
        Import-Module $modulePath -Force
    }
}

Describe 'Get-TenantEmail' {
    It 'Returns John Doe email for account 001JDOE' {
        Get-TenantEmail -SettingsPath $settingsPath -TenantCode '001JDOE' | Should -Be 'john.doe@giraffesdoexist.com'
    }

    It 'Returns Bill Cooper email for account 002BCOO' {
        Get-TenantEmail -SettingsPath $settingsPath -TenantCode '002BCOO' | Should -Be 'bill.cooper@giraffesdoexist.com'
    }

    It 'Throws a descriptive error for an unknown tenant account code' {
        { Get-TenantEmail -SettingsPath $settingsPath -TenantCode 'UNKNOWN' } | Should -Throw -ExpectedMessage '*Unknown tenant account code*'
    }
}