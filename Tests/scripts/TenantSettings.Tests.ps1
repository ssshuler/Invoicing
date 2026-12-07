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
    $modulePath = Join-Path $repositoryRoot 'Cli\Scripts\Settings.psm1'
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

Describe 'Get-TenantProperty' {
    It 'Returns existing property for account 001JDOE' {
        $propertyName = "name"
        Get-TenantProperty -SettingsPath $settingsPath -TenantCode '001JDOE' -PropertyName $propertyName | Should -Be 'John Doe'
    }

    It 'Returns null for non-existing property for account 001JDOE' {
        $propertyName = "non-existing-property"
        Get-TenantProperty -SettingsPath $settingsPath -TenantCode '001JDOE' -PropertyName $propertyName | Should -Be ''
    }
}

Describe 'Format-Template' {
    It 'Replaces a property token' {
        $template = 'Dear {name}'
        $values = ConvertFrom-Json '{"name": "Name Surname"}'
        Format-Template -Template $template -Values $values | Should -Be 'Dear Name Surname'
    }
    It 'Uses fallback when the preferred property is missing' {
        $template = 'Dear {contact_name?name}'
        $values = ConvertFrom-Json '{"name": "Name Surname"}'
        Format-Template -Template $template -Values $values | Should -Be 'Dear Name Surname'
    }
    It 'Uses preferred property when both properties exist' {
        $template = 'Dear {contact_name?name}'
        $values = ConvertFrom-Json '{"name": "Name Surname", "contact_name": "Contact Name"}'
        Format-Template -Template $template -Values $values | Should -Be 'Dear Contact Name'
    }
    It 'Uses chained fallback when preferred properties do not exist' {
        $template = 'Dear {contact_name?name?default}'
        $values = ConvertFrom-Json '{"default": "Default"}'
        Format-Template -Template $template -Values $values | Should -Be 'Dear Default'
    }
    It 'Uses literal fallback value when preferred property does not exist' {
        $template = 'Dear {name?"customer"}'
        $values = ConvertFrom-Json '{}'
        Format-Template -Template $template -Values $values | Should -Be 'Dear customer'
    }
    It 'Uses literal value' {
        $template = 'Dear {"customer"}'
        $values = ConvertFrom-Json '{}'
        Format-Template -Template $template -Values $values | Should -Be 'Dear customer'
    }
    It 'Accepts question mark in literal value' {
        $template = 'Dear {"customer?"}'
        $values = ConvertFrom-Json '{}'
        Format-Template -Template $template -Values $values | Should -Be 'Dear customer?'
    }
    It 'Accepts escaped double quote in literal value' {
        $template = 'Dear {"\"customer\" Ltd"}'
        $values = ConvertFrom-Json '{}'
        Format-Template -Template $template -Values $values | Should -Be 'Dear "customer" Ltd'
    }
    It 'Accepts escaped quotation marks and question marks in literal value' {
        $template = 'Dear {"customer''s \"friend\"?"}'
        $values = ConvertFrom-Json '{}'
        Format-Template -Template $template -Values $values | Should -Be 'Dear customer''s "friend"?'
    }
    It 'Uses literal fallback value when preferred property does not exist, but property with literal fallback name is defined' {
        $template = 'Dear {name?"customer"}'
        $values = ConvertFrom-Json '{"customer": "Valued Customer"}'
        Format-Template -Template $template -Values $values | Should -Be 'Dear customer'
    }
    It 'Throws error when property does not exist' {
        $template = 'Dear {name}'
        $values = ConvertFrom-Json '{}'
        { Format-Template -Template $template -Values $values } | Should -Throw -ExpectedMessage '*Undefined token value for {name}*'
    }
    It 'Throws error when neither property exists' {
        $template = 'Dear {contact_name?name}'
        $values = ConvertFrom-Json '{}'
        { Format-Template -Template $template -Values $values } | Should -Throw -ExpectedMessage '*Undefined token value for {contact_name?name}*'
    }
    It 'Does not throw for empty property value' {
        $template = 'Dear {name}'
        $values = ConvertFrom-Json '{"name": ""}'
        Format-Template -Template $template -Values $values | Should -Be 'Dear '
    }
    It 'Handles special characters in replacement values' {
        $template = 'Dear {name}'
        $values = ConvertFrom-Json '{"name": "$100 (test)"}'
        Format-Template -Template $template -Values $values | Should -Be 'Dear $100 (test)'
    }
    It 'Replaces multiple tokens' {
        $template = 'Dear {name}, your account is {account}'
        $values = ConvertFrom-Json '{"name": "John", "account": "001JDOE"}'
        Format-Template -Template $template -Values $values | Should -Be 'Dear John, your account is 001JDOE'
    }
    It 'Calculates template value for mixed property tokens' {
        $template = "Dear {contact_name?name} or {name}"
        $valuesJson = '{"name": "Name Surname", "contact_name": "Contact Name"}'
        $values = ConvertFrom-Json $valuesJson
        Format-Template -Template $template -Values $values | Should -Be 'Dear Contact Name or Name Surname'
    }
}