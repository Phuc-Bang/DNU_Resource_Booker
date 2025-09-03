# DNU Resource Booker - Test Runner Script
# PowerShell script để chạy tất cả tests trong dự án

param(
    [string]$TestType = "all",  # all, backend, frontend, unit, integration
    [switch]$Coverage,
    [switch]$Verbose,
    [switch]$Help
)

# Colors for output
$Green = "Green"
$Red = "Red"
$Yellow = "Yellow"
$Cyan = "Cyan"

function Write-ColorOutput {
    param(
        [string]$Message,
        [string]$Color = "White"
    )
    Write-Host $Message -ForegroundColor $Color
}

function Show-Help {
    Write-ColorOutput "DNU Resource Booker - Test Runner" $Cyan
    Write-ColorOutput "==================================" $Cyan
    Write-ColorOutput ""
    Write-ColorOutput "Usage:" $Yellow
    Write-ColorOutput "  .\run-tests.ps1 [options]" $Yellow
    Write-ColorOutput ""
    Write-ColorOutput "Options:" $Yellow
    Write-ColorOutput "  -TestType <type>     Test type to run:" $Yellow
    Write-ColorOutput "                        - all (default)" $Yellow
    Write-ColorOutput "                        - backend" $Yellow
    Write-ColorOutput "                        - frontend" $Yellow
    Write-ColorOutput "                        - unit" $Yellow
    Write-ColorOutput "                        - integration" $Yellow
    Write-ColorOutput "  -Coverage            Generate coverage report" $Yellow
    Write-ColorOutput "  -Verbose             Verbose output" $Yellow
    Write-ColorOutput "  -Help                Show this help" $Yellow
    Write-ColorOutput ""
    Write-ColorOutput "Examples:" $Yellow
    Write-ColorOutput "  .\run-tests.ps1" $Yellow
    Write-ColorOutput "  .\run-tests.ps1 -TestType backend -Coverage" $Yellow
    Write-ColorOutput "  .\run-tests.ps1 -TestType unit -Verbose" $Yellow
}

function Test-Prerequisites {
    Write-ColorOutput "Checking prerequisites..." $Cyan
    
    # Check if dotnet is installed
    try {
        $dotnetVersion = dotnet --version
        Write-ColorOutput "✓ .NET SDK found: $dotnetVersion" $Green
    }
    catch {
        Write-ColorOutput "✗ .NET SDK not found. Please install .NET 9.0 SDK" $Red
        exit 1
    }
    
    # Check if test projects exist
    $backendTestPath = "Tests/Backend.Tests/DNUResourceBooker.API.Tests.csproj"
    $frontendTestPath = "Tests/Frontend.Tests/DNUResourceBooker.Web.Tests.csproj"
    
    if (-not (Test-Path $backendTestPath)) {
        Write-ColorOutput "✗ Backend test project not found: $backendTestPath" $Red
        exit 1
    }
    
    if (-not (Test-Path $frontendTestPath)) {
        Write-ColorOutput "✗ Frontend test project not found: $frontendTestPath" $Red
        exit 1
    }
    
    Write-ColorOutput "✓ All prerequisites met" $Green
}

function Invoke-TestProject {
    param(
        [string]$ProjectPath,
        [string]$ProjectName,
        [bool]$Coverage = $false,
        [bool]$Verbose = $false
    )
    
    Write-ColorOutput "Running tests for $ProjectName..." $Cyan
    
    $testArgs = @("test", $ProjectPath)
    
    if ($Coverage) {
        $testArgs += "--collect:`"XPlat Code Coverage`""
        $testArgs += "--results-directory", "./coverage/$ProjectName"
    }
    
    if ($Verbose) {
        $testArgs += "--verbosity", "normal"
    }
    
    $testArgs += "--logger", "console;verbosity=normal"
    
    try {
        $result = & dotnet $testArgs
        
        if ($LASTEXITCODE -eq 0) {
            Write-ColorOutput "✓ $ProjectName tests passed" $Green
            return $true
        }
        else {
            Write-ColorOutput "✗ $ProjectName tests failed" $Red
            return $false
        }
    }
    catch {
        Write-ColorOutput "✗ Error running $ProjectName tests: $_" $Red
        return $false
    }
}

function Invoke-UnitTests {
    Write-ColorOutput "Running unit tests..." $Cyan
    
    $backendUnitTests = @(
        "Tests/Backend.Tests/Services/NguoiDungServiceTests.cs",
        "Tests/Backend.Tests/Services/TaiNguyenServiceTests.cs",
        "Tests/Backend.Tests/Services/LichTaiNguyenServiceTests.cs",
        "Tests/Frontend.Tests/Controllers/HomeControllerTests.cs"
    )
    
    $allPassed = $true
    
    foreach ($testFile in $backendUnitTests) {
        if (Test-Path $testFile) {
            Write-ColorOutput "  Testing $testFile" $Yellow
            # In a real scenario, you might want to run specific test classes
            # For now, we'll run the entire project
        }
    }
    
    # Run backend unit tests
    $backendPassed = Invoke-TestProject -ProjectPath "Tests/Backend.Tests/DNUResourceBooker.API.Tests.csproj" -ProjectName "Backend" -Coverage $Coverage -Verbose $Verbose
    
    # Run frontend unit tests
    $frontendPassed = Invoke-TestProject -ProjectPath "Tests/Frontend.Tests/DNUResourceBooker.Web.Tests.csproj" -ProjectName "Frontend" -Coverage $Coverage -Verbose $Verbose
    
    return $backendPassed -and $frontendPassed
}

function Invoke-IntegrationTests {
    Write-ColorOutput "Running integration tests..." $Cyan
    
    $integrationTests = @(
        "Tests/Backend.Tests/Integration/ApiIntegrationTests.cs"
    )
    
    $allPassed = $true
    
    foreach ($testFile in $integrationTests) {
        if (Test-Path $testFile) {
            Write-ColorOutput "  Testing $testFile" $Yellow
        }
    }
    
    # Run backend integration tests
    $backendPassed = Invoke-TestProject -ProjectPath "Tests/Backend.Tests/DNUResourceBooker.API.Tests.csproj" -ProjectName "Backend-Integration" -Coverage $Coverage -Verbose $Verbose
    
    return $backendPassed
}

function Show-TestSummary {
    param(
        [bool]$AllPassed,
        [int]$TotalTests,
        [int]$PassedTests,
        [int]$FailedTests
    )
    
    Write-ColorOutput ""
    Write-ColorOutput "Test Summary" $Cyan
    Write-ColorOutput "============" $Cyan
    Write-ColorOutput "Total Tests: $TotalTests" $Yellow
    Write-ColorOutput "Passed: $PassedTests" $Green
    Write-ColorOutput "Failed: $FailedTests" $Red
    
    if ($AllPassed) {
        Write-ColorOutput ""
        Write-ColorOutput "🎉 All tests passed successfully!" $Green
    }
    else {
        Write-ColorOutput ""
        Write-ColorOutput "❌ Some tests failed. Please check the output above." $Red
    }
}

function Show-CoverageInfo {
    if ($Coverage) {
        Write-ColorOutput ""
        Write-ColorOutput "Coverage Reports Generated:" $Cyan
        Write-ColorOutput "==========================" $Cyan
        
        $coverageDirs = Get-ChildItem -Path "./coverage" -Directory -ErrorAction SilentlyContinue
        
        if ($coverageDirs) {
            foreach ($dir in $coverageDirs) {
                Write-ColorOutput "  $($dir.Name): $($dir.FullName)" $Yellow
            }
            
            Write-ColorOutput ""
            Write-ColorOutput "To view coverage reports, install ReportGenerator and run:" $Yellow
            Write-ColorOutput "  reportgenerator -reports:./coverage/*/coverage.cobertura.xml -targetdir:./coverage/report" $Yellow
        }
        else {
            Write-ColorOutput "  No coverage reports found" $Red
        }
    }
}

# Main execution
if ($Help) {
    Show-Help
    exit 0
}

Write-ColorOutput "DNU Resource Booker - Test Runner" $Cyan
Write-ColorOutput "==================================" $Cyan
Write-ColorOutput ""

# Check prerequisites
Test-Prerequisites

Write-ColorOutput ""
Write-ColorOutput "Starting test execution..." $Cyan
Write-ColorOutput "Test Type: $TestType" $Yellow
Write-ColorOutput "Coverage: $Coverage" $Yellow
Write-ColorOutput "Verbose: $Verbose" $Yellow
Write-ColorOutput ""

$startTime = Get-Date
$allPassed = $true
$totalTests = 0
$passedTests = 0
$failedTests = 0

# Create coverage directory if needed
if ($Coverage) {
    if (-not (Test-Path "./coverage")) {
        New-Item -ItemType Directory -Path "./coverage" | Out-Null
    }
}

# Run tests based on type
switch ($TestType.ToLower()) {
    "all" {
        Write-ColorOutput "Running all tests..." $Cyan
        
        # Backend tests
        $backendPassed = Invoke-TestProject -ProjectPath "Tests/Backend.Tests/DNUResourceBooker.API.Tests.csproj" -ProjectName "Backend" -Coverage $Coverage -Verbose $Verbose
        $allPassed = $allPassed -and $backendPassed
        
        # Frontend tests
        $frontendPassed = Invoke-TestProject -ProjectPath "Tests/Frontend.Tests/DNUResourceBooker.Web.Tests.csproj" -ProjectName "Frontend" -Coverage $Coverage -Verbose $Verbose
        $allPassed = $allPassed -and $frontendPassed
    }
    "backend" {
        $backendPassed = Invoke-TestProject -ProjectPath "Tests/Backend.Tests/DNUResourceBooker.API.Tests.csproj" -ProjectName "Backend" -Coverage $Coverage -Verbose $Verbose
        $allPassed = $backendPassed
    }
    "frontend" {
        $frontendPassed = Invoke-TestProject -ProjectPath "Tests/Frontend.Tests/DNUResourceBooker.Web.Tests.csproj" -ProjectName "Frontend" -Coverage $Coverage -Verbose $Verbose
        $allPassed = $frontendPassed
    }
    "unit" {
        $unitPassed = Invoke-UnitTests
        $allPassed = $unitPassed
    }
    "integration" {
        $integrationPassed = Invoke-IntegrationTests
        $allPassed = $integrationPassed
    }
    default {
        Write-ColorOutput "Unknown test type: $TestType" $Red
        Write-ColorOutput "Use -Help to see available options" $Yellow
        exit 1
    }
}

$endTime = Get-Date
$duration = $endTime - $startTime

Write-ColorOutput ""
Write-ColorOutput "Test execution completed in $($duration.TotalSeconds.ToString('F2')) seconds" $Cyan

# Show summary
Show-TestSummary -AllPassed $allPassed -TotalTests $totalTests -PassedTests $passedTests -FailedTests $failedTests

# Show coverage info
Show-CoverageInfo

# Exit with appropriate code
if ($allPassed) {
    exit 0
}
else {
    exit 1
} 