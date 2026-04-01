#!/bin/bash

# Railway + Squarespace DNS Verification Script
# This script helps verify your complete Railway setup

echo "🚂 Railway + Squarespace DNS Setup Verification"
echo "=============================================="
echo ""

# Colors
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m'

print_status() {
    echo -e "${BLUE}[INFO]${NC} $1"
}

print_success() {
    echo -e "${GREEN}[✅ SUCCESS]${NC} $1"
}

print_warning() {
    echo -e "${YELLOW}[⚠️  WARNING]${NC} $1"
}

print_error() {
    echo -e "${RED}[❌ ERROR]${NC} $1"
}

print_section() {
    echo ""
    echo -e "${BLUE}=== $1 ===${NC}"
}

# Test DNS resolution
test_dns() {
    local domain=$1
    local description=$2
    
    print_status "Testing DNS for $domain..."
    
    if command -v nslookup >/dev/null 2>&1; then
        if nslookup "$domain" >/dev/null 2>&1; then
            local result=$(nslookup "$domain" | grep -E "Address:|canonical name" | tail -1)
            print_success "$description DNS resolves: $result"
            return 0
        else
            print_error "$description DNS does not resolve"
            return 1
        fi
    else
        print_warning "nslookup not available, using ping test"
        if ping -c 1 -W 3 "$domain" >/dev/null 2>&1; then
            print_success "$description is reachable"
            return 0
        else
            print_error "$description is not reachable"
            return 1
        fi
    fi
}

# Test HTTP endpoint
test_endpoint() {
    local url=$1
    local expected_status=${2:-200}
    local description=$3
    
    print_status "Testing $description: $url"
    
    if command -v curl >/dev/null 2>&1; then
        local response=$(curl -s -w "HTTPSTATUS:%{http_code}" -m 10 "$url" 2>/dev/null || echo "HTTPSTATUS:000")
        local http_code=$(echo "$response" | tr -d '\n' | sed -e 's/.*HTTPSTATUS://')
        local body=$(echo "$response" | sed -E 's/HTTPSTATUS:[0-9]{3}$//')
        
        if [ "$http_code" -eq "$expected_status" ]; then
            print_success "$description returned HTTP $http_code"
            if [ -n "$body" ] && [ ${#body} -lt 200 ]; then
                echo "   Response: $body"
            fi
            return 0
        else
            print_error "$description returned HTTP $http_code (expected $expected_status)"
            if [ -n "$body" ] && [ ${#body} -lt 500 ]; then
                echo "   Response: $body"
            fi
            return 1
        fi
    else
        print_error "curl not available for testing"
        return 1
    fi
}

# Main verification
main() {
    print_section "🌐 DNS Resolution Check"
    
    # Test custom domain DNS
    api_dns_ok=false
    if test_dns "api.staxs.dev" "API custom domain"; then
        api_dns_ok=true
    fi
    
    # Test if DNS points to Railway
    if [ "$api_dns_ok" = true ]; then
        print_status "Checking if api.staxs.dev points to Railway..."
        if nslookup api.staxs.dev | grep -q "railway"; then
            print_success "DNS correctly points to Railway infrastructure"
        else
            print_warning "DNS may not be pointing to Railway (check CNAME record)"
        fi
    fi
    
    print_section "🚂 Railway Service Tests"
    
    # Test Railway direct URL (if provided)
    print_status "Testing Railway direct service URLs..."
    print_status "Note: We need the actual Railway service URL from your dashboard"
    
    # Common Railway URL patterns to test
    railway_patterns=(
        "staxs-wallet-production"
        "staxs-wallet-api-production" 
        "staxs-wallet-main"
        "api-staxs-wallet"
    )
    
    railway_working=false
    working_url=""
    
    for pattern in "${railway_patterns[@]}"; do
        test_url="https://${pattern}.up.railway.app"
        print_status "Trying pattern: $test_url"
        
        if test_endpoint "$test_url/health" 200 "Railway health check"; then
            railway_working=true
            working_url="$test_url"
            break
        fi
    done
    
    # Test custom domain if DNS is working
    if [ "$api_dns_ok" = true ]; then
        print_section "🌐 Custom Domain API Test"
        if test_endpoint "https://api.staxs.dev/health" 200 "Custom domain health check"; then
            print_success "Custom domain API is working!"
            working_url="https://api.staxs.dev"
        else
            print_error "Custom domain API not responding (check Railway custom domain setup)"
        fi
    fi
    
    print_section "📊 Summary & Next Steps"
    
    if [ "$railway_working" = true ]; then
        print_success "Found working Railway API at: $working_url"
        echo ""
        echo -e "${GREEN}✅ Your API is accessible at: $working_url${NC}"
        echo ""
        echo "🔧 Update your Vercel frontend environment variable:"
        echo "   VITE_API_BASE_URL=$working_url"
        echo ""
        echo "🧪 Test endpoints:"
        echo "   Health: $working_url/health"
        echo "   Swagger: $working_url/swagger"
        echo "   Auth: $working_url/api/auth/register"
    else
        print_error "No working Railway API found"
        echo ""
        echo "🔧 To fix this:"
        echo "1. Go to Railway Dashboard → Your API service"
        echo "2. Check service status (should be 'Active')"
        echo "3. Check Settings → Domains for the actual URL"
        echo "4. Check Logs for deployment errors"
        echo "5. Verify environment variables are set"
    fi
    
    echo ""
    print_section "🗄️  PostgreSQL Database Check"
    echo "To verify PostgreSQL:"
    echo "1. Railway Dashboard → PostgreSQL service (should be 'Active')"
    echo "2. API service should have DATABASE_URL environment variable"
    echo "3. Test database connection via API endpoints"
    
    if [ "$railway_working" = true ]; then
        echo ""
        echo "🧪 Test database via API:"
        echo "   curl -X POST $working_url/api/auth/register \\"
        echo "        -H 'Content-Type: application/json' \\"
        echo "        -d '{\"email\":\"test@example.com\",\"username\":\"test\",\"password\":\"Test123!\"}'"
    fi
    
    echo ""
    print_section "📋 Checklist for Railway + Squarespace Setup"
    echo ""
    echo "🌐 Squarespace DNS:"
    echo "   □ CNAME: api → your-railway-service.railway.app"
    echo "   □ TTL: Auto or 300 seconds"
    echo ""
    echo "🚂 Railway Setup:"
    echo "   □ API service status: Active"
    echo "   □ PostgreSQL service status: Active"
    echo "   □ Services connected (DATABASE_URL exists)"
    echo "   □ All environment variables configured"
    echo "   □ Custom domain api.staxs.dev added (optional)"
    echo ""
    echo "🔗 Integration:"
    echo "   □ API health endpoint responds"
    echo "   □ Database migrations completed"
    echo "   □ CORS configured for wallet.staxs.dev"
    echo "   □ Vercel VITE_API_BASE_URL points to working URL"
}

# Show usage if no arguments and help requested
if [[ "${BASH_SOURCE[0]}" == "${0}" ]]; then
    if [[ "${1:-}" == "-h" ]] || [[ "${1:-}" == "--help" ]]; then
        echo "Usage: $0"
        echo ""
        echo "This script verifies your Railway + Squarespace DNS setup for Staxs Wallet"
        echo ""
        echo "What it checks:"
        echo "  - DNS resolution for api.staxs.dev"
        echo "  - Railway service accessibility"  
        echo "  - API endpoint responses"
        echo "  - Integration status"
        echo ""
        echo "Run without arguments to perform full verification."
        exit 0
    fi
    
    main "$@"
fi