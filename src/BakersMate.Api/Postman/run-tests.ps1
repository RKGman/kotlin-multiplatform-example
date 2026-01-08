# BakersMate API - Postman Tests Runner
# This script runs the Postman collection using Newman

param(
    [string]$Environment = "Local",
    [string]$ReportFormat = "cli,html",
    [string]$OutputDir = "test-results"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  BakersMate API - Test Runner" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if Newman is installed
Write-Host "Checking for Newman..." -ForegroundColor Yellow
$newmanVersion = newman --version 2>$null
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Newman is not installed!" -ForegroundColor Red
    Write-Host "Install Newman with: npm install -g newman newman-reporter-html" -ForegroundColor Yellow
    exit 1
}
Write-Host "✅ Newman version: $newmanVersion" -ForegroundColor Green
Write-Host ""

# Determine environment file
$envFile = switch ($Environment) {
    "Local" { "BakersMate-Local.postman_environment.json" }
    "Azure" { "BakersMate-Azure.postman_environment.json" }
    default { "BakersMate-Local.postman_environment.json" }
}

Write-Host "Environment: $Environment" -ForegroundColor Cyan
Write-Host "Environment File: $envFile" -ForegroundColor Cyan
Write-Host ""

# Check if API is running (for local environment)
if ($Environment -eq "Local") {
    Write-Host "Checking if API is running..." -ForegroundColor Yellow
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:7071" -Method Get -TimeoutSec 2 -ErrorAction SilentlyContinue
        Write-Host "✅ API is running" -ForegroundColor Green
    }
    catch {
        Write-Host "⚠️  Warning: Could not connect to API at http://localhost:7071" -ForegroundColor Yellow
        Write-Host "Make sure the API is running: cd BakersMate.Api && func start" -ForegroundColor Yellow
    }
    Write-Host ""
}

# Create output directory
if (!(Test-Path $OutputDir)) {
    New-Item -ItemType Directory -Path $OutputDir | Out-Null
    Write-Host "Created output directory: $OutputDir" -ForegroundColor Green
}

# Run Newman
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Running API Tests..." -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$htmlReport = "$OutputDir/test-report-$timestamp.html"

newman run "BakersMate-API.postman_collection.json" `
    --environment $envFile `
    --reporters $ReportFormat `
    --reporter-html-export $htmlReport `
    --color on `
    --timeout-request 10000

$exitCode = $LASTEXITCODE

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Test Results" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

if ($exitCode -eq 0) {
    Write-Host "✅ All tests passed!" -ForegroundColor Green
    if ($ReportFormat.Contains("html")) {
        Write-Host "📊 HTML Report: $htmlReport" -ForegroundColor Cyan
    }
} else {
    Write-Host "❌ Some tests failed!" -ForegroundColor Red
    Write-Host "Check the output above for details." -ForegroundColor Yellow
}

Write-Host ""
exit $exitCode
