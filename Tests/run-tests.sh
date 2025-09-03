#!/bin/bash

# DNU Resource Booker - Test Runner Script
# Bash script để chạy tất cả tests trong dự án

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

# Default values
TEST_TYPE="all"
COVERAGE=false
VERBOSE=false
HELP=false

# Function to print colored output
print_color() {
    local color=$1
    local message=$2
    echo -e "${color}${message}${NC}"
}

# Function to show help
show_help() {
    print_color $CYAN "DNU Resource Booker - Test Runner"
    print_color $CYAN "=================================="
    echo ""
    print_color $YELLOW "Usage:"
    print_color $YELLOW "  ./run-tests.sh [options]"
    echo ""
    print_color $YELLOW "Options:"
    print_color $YELLOW "  -t, --type <type>     Test type to run:"
    print_color $YELLOW "                         - all (default)"
    print_color $YELLOW "                         - backend"
    print_color $YELLOW "                         - frontend"
    print_color $YELLOW "                         - unit"
    print_color $YELLOW "                         - integration"
    print_color $YELLOW "  -c, --coverage        Generate coverage report"
    print_color $YELLOW "  -v, --verbose         Verbose output"
    print_color $YELLOW "  -h, --help            Show this help"
    echo ""
    print_color $YELLOW "Examples:"
    print_color $YELLOW "  ./run-tests.sh"
    print_color $YELLOW "  ./run-tests.sh -t backend -c"
    print_color $YELLOW "  ./run-tests.sh -t unit -v"
}

# Function to check prerequisites
check_prerequisites() {
    print_color $CYAN "Checking prerequisites..."
    
    # Check if dotnet is installed
    if ! command -v dotnet &> /dev/null; then
        print_color $RED "✗ .NET SDK not found. Please install .NET 9.0 SDK"
        exit 1
    else
        DOTNET_VERSION=$(dotnet --version)
        print_color $GREEN "✓ .NET SDK found: $DOTNET_VERSION"
    fi
    
    # Check if test projects exist
    BACKEND_TEST_PATH="Tests/Backend.Tests/DNUResourceBooker.API.Tests.csproj"
    FRONTEND_TEST_PATH="Tests/Frontend.Tests/DNUResourceBooker.Web.Tests.csproj"
    
    if [ ! -f "$BACKEND_TEST_PATH" ]; then
        print_color $RED "✗ Backend test project not found: $BACKEND_TEST_PATH"
        exit 1
    fi
    
    if [ ! -f "$FRONTEND_TEST_PATH" ]; then
        print_color $RED "✗ Frontend test project not found: $FRONTEND_TEST_PATH"
        exit 1
    fi
    
    print_color $GREEN "✓ All prerequisites met"
}

# Function to run test project
run_test_project() {
    local project_path=$1
    local project_name=$2
    local coverage=$3
    local verbose=$4
    
    print_color $CYAN "Running tests for $project_name..."
    
    local test_args=("test" "$project_path")
    
    if [ "$coverage" = true ]; then
        test_args+=("--collect:XPlat Code Coverage")
        test_args+=("--results-directory" "./coverage/$project_name")
    fi
    
    if [ "$verbose" = true ]; then
        test_args+=("--verbosity" "normal")
    fi
    
    test_args+=("--logger" "console;verbosity=normal")
    
    if dotnet "${test_args[@]}"; then
        print_color $GREEN "✓ $project_name tests passed"
        return 0
    else
        print_color $RED "✗ $project_name tests failed"
        return 1
    fi
}

# Function to run unit tests
run_unit_tests() {
    print_color $CYAN "Running unit tests..."
    
    local backend_unit_tests=(
        "Tests/Backend.Tests/Services/NguoiDungServiceTests.cs"
        "Tests/Backend.Tests/Services/TaiNguyenServiceTests.cs"
        "Tests/Backend.Tests/Services/LichTaiNguyenServiceTests.cs"
        "Tests/Frontend.Tests/Controllers/HomeControllerTests.cs"
    )
    
    for test_file in "${backend_unit_tests[@]}"; do
        if [ -f "$test_file" ]; then
            print_color $YELLOW "  Testing $test_file"
        fi
    done
    
    # Run backend unit tests
    run_test_project "Tests/Backend.Tests/DNUResourceBooker.API.Tests.csproj" "Backend" "$COVERAGE" "$VERBOSE"
    local backend_passed=$?
    
    # Run frontend unit tests
    run_test_project "Tests/Frontend.Tests/DNUResourceBooker.Web.Tests.csproj" "Frontend" "$COVERAGE" "$VERBOSE"
    local frontend_passed=$?
    
    if [ $backend_passed -eq 0 ] && [ $frontend_passed -eq 0 ]; then
        return 0
    else
        return 1
    fi
}

# Function to run integration tests
run_integration_tests() {
    print_color $CYAN "Running integration tests..."
    
    local integration_tests=(
        "Tests/Backend.Tests/Integration/ApiIntegrationTests.cs"
    )
    
    for test_file in "${integration_tests[@]}"; do
        if [ -f "$test_file" ]; then
            print_color $YELLOW "  Testing $test_file"
        fi
    done
    
    # Run backend integration tests
    run_test_project "Tests/Backend.Tests/DNUResourceBooker.API.Tests.csproj" "Backend-Integration" "$COVERAGE" "$VERBOSE"
    return $?
}

# Function to show test summary
show_test_summary() {
    local all_passed=$1
    local total_tests=$2
    local passed_tests=$3
    local failed_tests=$4
    
    echo ""
    print_color $CYAN "Test Summary"
    print_color $CYAN "============"
    print_color $YELLOW "Total Tests: $total_tests"
    print_color $GREEN "Passed: $passed_tests"
    print_color $RED "Failed: $failed_tests"
    
    if [ "$all_passed" = true ]; then
        echo ""
        print_color $GREEN "🎉 All tests passed successfully!"
    else
        echo ""
        print_color $RED "❌ Some tests failed. Please check the output above."
    fi
}

# Function to show coverage info
show_coverage_info() {
    if [ "$COVERAGE" = true ]; then
        echo ""
        print_color $CYAN "Coverage Reports Generated:"
        print_color $CYAN "=========================="
        
        if [ -d "./coverage" ]; then
            for dir in ./coverage/*/; do
                if [ -d "$dir" ]; then
                    local dir_name=$(basename "$dir")
                    print_color $YELLOW "  $dir_name: $(realpath "$dir")"
                fi
            done
            
            echo ""
            print_color $YELLOW "To view coverage reports, install ReportGenerator and run:"
            print_color $YELLOW "  reportgenerator -reports:./coverage/*/coverage.cobertura.xml -targetdir:./coverage/report"
        else
            print_color $RED "  No coverage reports found"
        fi
    fi
}

# Parse command line arguments
while [[ $# -gt 0 ]]; do
    case $1 in
        -t|--type)
            TEST_TYPE="$2"
            shift 2
            ;;
        -c|--coverage)
            COVERAGE=true
            shift
            ;;
        -v|--verbose)
            VERBOSE=true
            shift
            ;;
        -h|--help)
            HELP=true
            shift
            ;;
        *)
            print_color $RED "Unknown option: $1"
            print_color $YELLOW "Use -h or --help to see available options"
            exit 1
            ;;
    esac
done

# Show help if requested
if [ "$HELP" = true ]; then
    show_help
    exit 0
fi

print_color $CYAN "DNU Resource Booker - Test Runner"
print_color $CYAN "=================================="
echo ""

# Check prerequisites
check_prerequisites

echo ""
print_color $CYAN "Starting test execution..."
print_color $YELLOW "Test Type: $TEST_TYPE"
print_color $YELLOW "Coverage: $COVERAGE"
print_color $YELLOW "Verbose: $VERBOSE"
echo ""

start_time=$(date +%s)
all_passed=true
total_tests=0
passed_tests=0
failed_tests=0

# Create coverage directory if needed
if [ "$COVERAGE" = true ]; then
    mkdir -p "./coverage"
fi

# Run tests based on type
case $TEST_TYPE in
    "all")
        print_color $CYAN "Running all tests..."
        
        # Backend tests
        run_test_project "Tests/Backend.Tests/DNUResourceBooker.API.Tests.csproj" "Backend" "$COVERAGE" "$VERBOSE"
        backend_passed=$?
        
        # Frontend tests
        run_test_project "Tests/Frontend.Tests/DNUResourceBooker.Web.Tests.csproj" "Frontend" "$COVERAGE" "$VERBOSE"
        frontend_passed=$?
        
        if [ $backend_passed -ne 0 ] || [ $frontend_passed -ne 0 ]; then
            all_passed=false
        fi
        ;;
    "backend")
        run_test_project "Tests/Backend.Tests/DNUResourceBooker.API.Tests.csproj" "Backend" "$COVERAGE" "$VERBOSE"
        if [ $? -ne 0 ]; then
            all_passed=false
        fi
        ;;
    "frontend")
        run_test_project "Tests/Frontend.Tests/DNUResourceBooker.Web.Tests.csproj" "Frontend" "$COVERAGE" "$VERBOSE"
        if [ $? -ne 0 ]; then
            all_passed=false
        fi
        ;;
    "unit")
        run_unit_tests
        if [ $? -ne 0 ]; then
            all_passed=false
        fi
        ;;
    "integration")
        run_integration_tests
        if [ $? -ne 0 ]; then
            all_passed=false
        fi
        ;;
    *)
        print_color $RED "Unknown test type: $TEST_TYPE"
        print_color $YELLOW "Use -h or --help to see available options"
        exit 1
        ;;
esac

end_time=$(date +%s)
duration=$((end_time - start_time))

echo ""
print_color $CYAN "Test execution completed in ${duration}s"

# Show summary
show_test_summary "$all_passed" "$total_tests" "$passed_tests" "$failed_tests"

# Show coverage info
show_coverage_info

# Exit with appropriate code
if [ "$all_passed" = true ]; then
    exit 0
else
    exit 1
fi 