[CmdletBinding()]
param(
    [string]$Account = '004MUS',
    [string]$SettingsPath = (Join-Path $PSScriptRoot 'settings.json')
)
$logDirectory = Join-Path $PSScriptRoot 'logs'
New-Item -ItemType Directory -Path $logDirectory -Force | Out-Null
$logPath = Join-Path $logDirectory "invoice-$Account-$(Get-Date -Format 'yyyy-MM').log"
Start-Transcript -Path $logPath -Append
try{
$ErrorActionPreference = 'Stop'
$exePath = Join-Path $PSScriptRoot 'createinvoice.exe'
$emailScript = Join-Path $PSScriptRoot 'scripts\Send-InvoiceEmail.ps1'

try {
    if (-not (Test-Path -LiteralPath $exePath -PathType Leaf)) {
        throw "Invoice executable not found: $exePath"
    }
    if (-not (Test-Path -LiteralPath $SettingsPath -PathType Leaf)) {
        throw "Settings file not found: $SettingsPath"
    }
    Write-Host "Creating invoice for account $Account..."
    $invoiceOutput = & $exePath --account $Account --settings $SettingsPath
    if ($LASTEXITCODE -ne 0) {
        throw "Invoice creation failed with exit code $LASTEXITCODE."
    }
    $pdfPath = (@($invoiceOutput) -join [Environment]::NewLine).Trim()
    if ([string]::IsNullOrWhiteSpace($pdfPath)) {
        throw 'Invoice executable did not return a PDF path.'
    }
    if (-not (Test-Path -LiteralPath $pdfPath -PathType Leaf)) {
        throw "Generated PDF not found: $pdfPath"
    }
    Write-Host "Sending invoice to tenant for account $Account..."
    & $emailScript -TenantCode $Account -PdfPath $pdfPath -SettingsPath $SettingsPath -ErrorAction Stop
    Write-Host "Invoice created and emailed successfully: $pdfPath"
}
catch {
    Write-Error $_
    exit 1
}}finally{
    Stop-Transcript
}