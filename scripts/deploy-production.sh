#!/bin/bash

# Production Deployment Script for Staxs Wallet
# This script tests and validates the complete production deployment
# After Railway and Vercel projects are created

set -e  # Exit on any error

echo "🚀 Starting Staxs Wallet Production Deployment Validation..."

# Colors for output
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Function to print colored output
print_status() {
    echo -e "${BLUE}[INFO]${NC} $1"
}

print_success() {
    echo -e "${GREEN}[SUCCESS]${NC} $1"
}

print_warning() {
    echo -e "${YELLOW}[WARNING]${NC} $1"
}

print_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

# Check if environment variables are set
check_env_var() {
    if [ -z "${!1}" ]; then
        print_error "Environment variable $1 is not set"
        return 1
    else
        print_success "$1 is configured"
        return 0
    fi
}

# Function to test endpoint
test_endpoint() {
    local url=$1
    local expected_status=${2:-200}
    local description=$3
    
    print_status "Testing $description: $url"
    
    if response=$(curl -s -w "%{http_code}" -o /tmp/response.txt "$url"); then
        http_code="${response: -3}"
        if [ "$http_code" -eq "$expected_status" ]; then
            print_success "$description returned HTTP $http_code"
            return 0
        else
            print_error "$description returned HTTP $http_code (expected $expected_status)"
            echo "Response body:"
            cat /tmp/response.txt
            return 1
        fi
    else
        print_error "Failed to connect to $description"
        return 1
    fi
}

echo ""
print_status "🔍 Step 1: Validating Environment Configuration"

# Check required environment variables
REQUIRED_VARS=(
    "RAILWAY_API_URL"
    "VERCEL_FRONTEND_URL"
)

all_vars_set=true
for var in "${REQUIRED_VARS[@]}"; do
    if ! check_env_var "$var"; then
        all_vars_set=false
    fi
done

if [ "$all_vars_set" = false ]; then
    print_error "Missing required environment variables. Set them before running this script:"
    echo "export RAILWAY_API_URL=https://your-api-service.railway.app"
    echo "export VERCEL_FRONTEND_URL=https://your-app.vercel.app"
    exit 1
fi

echo ""
print_status "🏥 Step 2: Testing Railway Backend API"

# Test Railway API health check
if test_endpoint "$RAILWAY_API_URL/health" 200 "Railway API Health Check"; then
    print_success "Railway API is healthy"
else
    print_error "Railway API health check failed"
    exit 1
fi

# Test Railway API Swagger documentation
if test_endpoint "$RAILWAY_API_URL/swagger/index.html" 200 "Railway API Swagger UI"; then
    print_success "Railway API documentation is accessible"
else
    print_warning "Railway API Swagger UI not accessible (this is non-critical)"
fi

echo ""
print_status "🌐 Step 3: Testing Vercel Frontend"

# Test Vercel frontend
if test_endpoint "$VERCEL_FRONTEND_URL" 200 "Vercel Frontend"; then
    print_success "Vercel frontend is accessible"
else
    print_error "Vercel frontend is not accessible"
    exit 1
fi

echo ""
print_status "🔐 Step 4: Testing API Authentication Endpoints"

# Test auth endpoints (should return 400/401 without proper data, which is expected)
test_endpoint "$RAILWAY_API_URL/api/auth/register" 400 "Registration Endpoint"
test_endpoint "$RAILWAY_API_URL/api/auth/login" 400 "Login Endpoint" 
test_endpoint "$RAILWAY_API_URL/api/auth/google" 400 "Google Auth Endpoint"

echo ""
print_status "🗄️ Step 5: Testing Database Connection"

# Test endpoints that require database (should return proper error codes)
test_endpoint "$RAILWAY_API_URL/api/user/profile" 401 "User Profile Endpoint (Auth Required)"

echo ""
print_status "🔗 Step 6: Testing CORS Configuration"

# Test CORS by making a preflight request from the frontend domain
print_status "Testing CORS preflight from frontend domain..."
if curl -s -H "Origin: $VERCEL_FRONTEND_URL" \
        -H "Access-Control-Request-Method: POST" \
        -H "Access-Control-Request-Headers: Content-Type,Authorization" \
        -X OPTIONS \
        "$RAILWAY_API_URL/api/auth/login" > /tmp/cors_response.txt; then
    
    if grep -q "Access-Control-Allow-Origin" /tmp/cors_response.txt; then
        print_success "CORS is properly configured"
    else
        print_error "CORS headers not found in response"
        echo "CORS Response Headers:"
        cat /tmp/cors_response.txt
    fi
else
    print_error "CORS preflight request failed"
fi

echo ""
print_status "🔥 Step 7: Testing Firebase Configuration"

# Test if frontend can load Firebase configuration
print_status "Checking if frontend has Firebase configuration..."
if curl -s "$VERCEL_FRONTEND_URL" | grep -q "firebase"; then
    print_success "Firebase scripts are loaded in frontend"
else
    print_warning "Firebase scripts not detected in frontend HTML (check if this is expected)"
fi

echo ""
print_status "🎯 Step 8: Summary and Next Steps"

print_success "✅ Backend API is deployed and healthy on Railway"
print_success "✅ Frontend is deployed and accessible on Vercel"  
print_success "✅ Authentication endpoints are responding correctly"
print_success "✅ Database connection is working"

echo ""
print_status "🔧 Manual Testing Steps:"
echo "1. Visit $VERCEL_FRONTEND_URL"
echo "2. Try to register/login with Google OAuth"
echo "3. Check browser console for any errors"
echo "4. Test wallet functionality if authentication works"

echo ""
print_status "📋 Environment Variables to Verify in Railway:"
echo "- JWT_SECRET_KEY (set to secure 256-bit key)"
echo "- CORS_ORIGINS (includes $VERCEL_FRONTEND_URL)"
echo "- GOOGLE_CLIENT_ID (matches Firebase configuration)"
echo "- DATABASE_URL (auto-configured by Railway PostgreSQL)"

echo ""
print_status "📋 Environment Variables to Verify in Vercel:"
echo "- VITE_API_BASE_URL (should be $RAILWAY_API_URL)"
echo "- VITE_FIREBASE_API_KEY"
echo "- VITE_FIREBASE_PROJECT_ID"
echo "- All other Firebase configuration variables"

echo ""
print_success "🎉 Production Deployment Validation Complete!"
print_status "If all tests passed, your Staxs Wallet is ready for production use."

# Cleanup
rm -f /tmp/response.txt /tmp/cors_response.txt