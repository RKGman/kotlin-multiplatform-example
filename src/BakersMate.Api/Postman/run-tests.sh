#!/bin/bash

# BakersMate API - Postman Tests Runner (Bash)
# This script runs the Postman collection using Newman

# Colors
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

# Default parameters
ENVIRONMENT="${1:-Local}"
REPORT_FORMAT="${2:-cli,html}"
OUTPUT_DIR="${3:-test-results}"

echo -e "${CYAN}========================================"
echo -e "  BakersMate API - Test Runner"
echo -e "========================================${NC}"
echo ""

# Check if Newman is installed
echo -e "${YELLOW}Checking for Newman...${NC}"
if ! command -v newman &> /dev/null; then
    echo -e "${RED}❌ Newman is not installed!${NC}"
    echo -e "${YELLOW}Install Newman with: npm install -g newman newman-reporter-html${NC}"
    exit 1
fi

NEWMAN_VERSION=$(newman --version)
echo -e "${GREEN}✅ Newman version: $NEWMAN_VERSION${NC}"
echo ""

# Determine environment file
case $ENVIRONMENT in
    "Local")
        ENV_FILE="BakersMate-Local.postman_environment.json"
        ;;
    "Azure")
        ENV_FILE="BakersMate-Azure.postman_environment.json"
        ;;
    *)
        ENV_FILE="BakersMate-Local.postman_environment.json"
        ;;
esac

echo -e "${CYAN}Environment: $ENVIRONMENT${NC}"
echo -e "${CYAN}Environment File: $ENV_FILE${NC}"
echo ""

# Check if API is running (for local environment)
if [ "$ENVIRONMENT" = "Local" ]; then
    echo -e "${YELLOW}Checking if API is running...${NC}"
    if curl -s --connect-timeout 2 http://localhost:7071 > /dev/null 2>&1; then
        echo -e "${GREEN}✅ API is running${NC}"
    else
        echo -e "${YELLOW}⚠️  Warning: Could not connect to API at http://localhost:7071${NC}"
        echo -e "${YELLOW}Make sure the API is running: cd BakersMate.Api && func start${NC}"
    fi
    echo ""
fi

# Create output directory
if [ ! -d "$OUTPUT_DIR" ]; then
    mkdir -p "$OUTPUT_DIR"
    echo -e "${GREEN}Created output directory: $OUTPUT_DIR${NC}"
fi

# Run Newman
echo -e "${CYAN}========================================"
echo -e "Running API Tests..."
echo -e "========================================${NC}"
echo ""

TIMESTAMP=$(date +"%Y%m%d_%H%M%S")
HTML_REPORT="$OUTPUT_DIR/test-report-$TIMESTAMP.html"

newman run "BakersMate-API.postman_collection.json" \
    --environment "$ENV_FILE" \
    --reporters "$REPORT_FORMAT" \
    --reporter-html-export "$HTML_REPORT" \
    --color on \
    --timeout-request 10000

EXIT_CODE=$?

echo ""
echo -e "${CYAN}========================================"
echo -e "Test Results"
echo -e "========================================${NC}"

if [ $EXIT_CODE -eq 0 ]; then
    echo -e "${GREEN}✅ All tests passed!${NC}"
    if [[ "$REPORT_FORMAT" == *"html"* ]]; then
        echo -e "${CYAN}📊 HTML Report: $HTML_REPORT${NC}"
    fi
else
    echo -e "${RED}❌ Some tests failed!${NC}"
    echo -e "${YELLOW}Check the output above for details.${NC}"
fi

echo ""
exit $EXIT_CODE
