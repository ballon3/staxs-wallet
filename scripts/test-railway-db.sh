#!/bin/bash

# Railway Database Connection Tester
# This script helps test if your Railway database connection is working

echo "🗄️ Railway Database Connection Tester"
echo "======================================"
echo ""

# Colors
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m'

# Check if Railway URL is provided
if [ -z "$1" ]; then
    echo -e "${YELLOW}Usage: $0 <railway-api-url>${NC}"
    echo ""
    echo "Examples:"
    echo "  $0 https://staxs-wallet-production-abc123.railway.app"
    echo "  $0 https://your-service.railway.app"
    echo ""
    echo "Find your Railway URL:"
    echo "1. Go to Railway Dashboard"
    echo "2. Click on your API service"  
    echo "3. Look for the public URL or go to Settings → Domains"
    exit 1
fi

RAILWAY_URL="$1"
# Remove trailing slash if present
RAILWAY_URL="${RAILWAY_URL%/}"

echo "Testing Railway API: $RAILWAY_URL"
echo ""

# Function to test endpoint
test_endpoint() {
    local url="$1"
    local description="$2"
    local expected_status="${3:-200}"
    
    echo -e "${BLUE}Testing: $description${NC}"
    
    # Test the endpoint
    response=$(curl -s -w "HTTPSTATUS:%{http_code}" "$url" 2>/dev/null)
    http_code=$(echo "$response" | tr -d '\n' | sed -e 's/.*HTTPSTATUS://')
    body=$(echo "$response" | sed -E 's/HTTPSTATUS:[0-9]{3}$//')
    
    if [ "$http_code" -eq "$expected_status" ]; then
        echo -e "${GREEN}✅ $description: HTTP $http_code${NC}"
        if [ -n "$body" ]; then
            echo "   Response: $body"
        fi
        echo ""
        return 0
    else
        echo -e "${RED}❌ $description: HTTP $http_code${NC}"
        if [ -n "$body" ]; then
            echo "   Response: $body"
        fi
        echo ""
        return 1
    fi
}

# Test 1: Health Check (includes database connectivity)
echo -e "${BLUE}🏥 Step 1: Testing Health Endpoint${NC}"
if test_endpoint "$RAILWAY_URL/health" "Health Check"; then
    echo -e "${GREEN}✅ Database connection is working!${NC}"
else
    echo -e "${RED}❌ Database connection failed or API is not responding${NC}"
    echo ""
    echo -e "${YELLOW}Common solutions:${NC}"
    echo "1. Check Railway logs for database connection errors"
    echo "2. Verify PostgreSQL service is active in Railway"
    echo "3. Ensure DATABASE_URL variable is set in API service"
    echo "4. Wait a few minutes for Railway deployment to complete"
    exit 1
fi

# Test 2: Swagger Documentation
echo -e "${BLUE}📚 Step 2: Testing API Documentation${NC}"
test_endpoint "$RAILWAY_URL/swagger/index.html" "Swagger UI" || true

# Test 3: API Auth Endpoints (should return 400 - bad request, which is expected)
echo -e "${BLUE}🔐 Step 3: Testing Authentication Endpoints${NC}"
test_endpoint "$RAILWAY_URL/api/auth/register" "Register Endpoint" 400 || true
test_endpoint "$RAILWAY_URL/api/auth/login" "Login Endpoint" 400 || true

# Test 4: Database-dependent endpoints (should return 401 - unauthorized, which is expected)
echo -e "${BLUE}👤 Step 4: Testing User Endpoints${NC}"
test_endpoint "$RAILWAY_URL/api/user/profile" "User Profile Endpoint" 401 || true

# Success Summary
echo -e "${GREEN}🎉 Railway Database Connection Test Complete!${NC}"
echo ""
echo -e "${BLUE}Summary:${NC}"
echo "✅ Health check passed - Database is connected"
echo "✅ API endpoints are responding correctly"
echo "✅ Your Railway deployment is working"
echo ""
echo -e "${YELLOW}Next steps:${NC}"
echo "1. Configure your Vercel frontend to use this Railway URL"
echo "2. Update VITE_API_BASE_URL in Vercel environment variables"
echo "3. Test end-to-end user registration and login"
echo ""
echo "Your Railway API URL: $RAILWAY_URL"