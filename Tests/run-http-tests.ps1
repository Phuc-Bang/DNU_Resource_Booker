# DNU Resource Booker - HTTP API Test Runner
# PowerShell script để chạy HTTP tests tự động

param(
    [string]$TestFile = "Quick_API_Tests.http",
    [string]$BaseUrl = "http://localhost:5287",
    [switch]$Verbose,
    [switch]$SaveResponses
)

Write-Host "🚀 DNU Resource Booker - HTTP API Test Runner" -ForegroundColor Green
Write-Host "================================================" -ForegroundColor Green

# Kiểm tra server có đang chạy không
Write-Host "🔍 Kiểm tra server..." -ForegroundColor Yellow
try {
    $healthResponse = Invoke-RestMethod -Uri "$BaseUrl/health" -Method GET -TimeoutSec 5
    Write-Host "✅ Server đang chạy" -ForegroundColor Green
} catch {
    Write-Host "❌ Server không chạy. Vui lòng khởi động server trước." -ForegroundColor Red
    Write-Host "   Chạy: dotnet run --project BackEnd/DNUResourceBooker.API" -ForegroundColor Yellow
    exit 1
}

# Tạo thư mục lưu responses nếu cần
if ($SaveResponses) {
    $responseDir = ".\test-responses\$(Get-Date -Format 'yyyy-MM-dd_HH-mm-ss')"
    New-Item -ItemType Directory -Path $responseDir -Force | Out-Null
    Write-Host "📁 Lưu responses vào: $responseDir" -ForegroundColor Cyan
}

# Đọc file test
$testFilePath = ".\Tests\$TestFile"
if (-not (Test-Path $testFilePath)) {
    Write-Host "❌ Không tìm thấy file test: $testFilePath" -ForegroundColor Red
    exit 1
}

Write-Host "📖 Đọc file test: $TestFile" -ForegroundColor Cyan

# Parse HTTP file và chạy tests
$content = Get-Content $testFilePath -Raw
$requests = $content -split '###' | Where-Object { $_.Trim() -ne '' }

$totalTests = 0
$passedTests = 0
$failedTests = 0

foreach ($request in $requests) {
    $lines = $request.Trim() -split "`n"
    $method = ""
    $url = ""
    $headers = @{}
    $body = ""
    $inBody = $false
    
    foreach ($line in $lines) {
        $line = $line.Trim()
        if ($line -eq "") { continue }
        
        # Parse method và URL
        if ($line -match '^(GET|POST|PUT|DELETE|PATCH)\s+(.+)$') {
            $method = $matches[1]
            $url = $matches[2]
            $totalTests++
            
            if ($Verbose) {
                Write-Host "`n🔧 Test $totalTests: $method $url" -ForegroundColor Cyan
            }
        }
        # Parse headers
        elseif ($line -match '^([^:]+):\s*(.+)$') {
            $headerName = $matches[1].Trim()
            $headerValue = $matches[2].Trim()
            $headers[$headerName] = $headerValue
        }
        # Parse body
        elseif ($line -eq '{') {
            $inBody = $true
        }
        elseif ($inBody) {
            if ($line -eq '}') {
                $inBody = $false
            } else {
                $body += $line + "`n"
            }
        }
    }
    
    # Chạy test nếu có method và URL
    if ($method -and $url) {
        try {
            # Thay thế variables
            $url = $url -replace '\{\{baseUrl\}\}', "$BaseUrl/api"
            
            # Chuẩn bị parameters cho Invoke-RestMethod
            $params = @{
                Uri = $url
                Method = $method
                TimeoutSec = 30
            }
            
            if ($headers.Count -gt 0) {
                $params.Headers = $headers
            }
            
            if ($body -and $method -in @('POST', 'PUT', 'PATCH')) {
                $params.Body = $body.Trim()
                $params.ContentType = 'application/json'
            }
            
            # Chạy request
            $response = Invoke-RestMethod @params
            
            # Kiểm tra response
            if ($response.thanhCong -eq $true -or $response.StatusCode -eq 200) {
                Write-Host "✅ PASS: $method $url" -ForegroundColor Green
                $passedTests++
            } else {
                Write-Host "❌ FAIL: $method $url" -ForegroundColor Red
                Write-Host "   Response: $($response | ConvertTo-Json -Depth 2)" -ForegroundColor Red
                $failedTests++
            }
            
            # Lưu response nếu cần
            if ($SaveResponses) {
                $fileName = "test_$totalTests`_$($method.ToLower())`_$(Get-Date -Format 'HHmmss').json"
                $response | ConvertTo-Json -Depth 5 | Out-File "$responseDir\$fileName"
            }
            
        } catch {
            Write-Host "❌ ERROR: $method $url" -ForegroundColor Red
            Write-Host "   Error: $($_.Exception.Message)" -ForegroundColor Red
            $failedTests++
        }
    }
}

# Tổng kết
Write-Host "`n📊 KẾT QUẢ TEST" -ForegroundColor Green
Write-Host "===============" -ForegroundColor Green
Write-Host "Tổng số test: $totalTests" -ForegroundColor White
Write-Host "Passed: $passedTests" -ForegroundColor Green
Write-Host "Failed: $failedTests" -ForegroundColor Red

if ($failedTests -eq 0) {
    Write-Host "`n🎉 Tất cả tests đều PASSED!" -ForegroundColor Green
} else {
    Write-Host "`n⚠️  Có $failedTests tests FAILED!" -ForegroundColor Yellow
}

# Hiển thị thời gian chạy
$endTime = Get-Date
Write-Host "`n⏱️  Thời gian chạy: $((Get-Date) - $startTime)" -ForegroundColor Cyan

# Gợi ý tiếp theo
Write-Host "`n💡 Gợi ý:" -ForegroundColor Yellow
Write-Host "   - Chạy với -Verbose để xem chi tiết từng test" -ForegroundColor White
Write-Host "   - Chạy với -SaveResponses để lưu responses" -ForegroundColor White
Write-Host "   - Sử dụng Postman Collection để test thủ công" -ForegroundColor White 