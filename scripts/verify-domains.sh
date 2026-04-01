#!/bin/bash

# Domain Verification Script for Staxs Wallet
# This script helps verify your domain configuration is working correctly

set -e

# Colors for output
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Default domains (change these to match your setup)
FRONTEND_DOMAIN="${FRONTEND_DOMAIN:-wallet.staxs.dev}"
API_DOMAIN="${API_DOMAIN:-api.staxs.dev}"

# Function to show DNS setup instructions
show_dns_setup() {
    echo -e "${YELLOW}🔧 DNS Setup Required in Squarespace:${NC}"
    echo ""
    echo "1. Login to Squarespace → Settings → Domains → staxs.dev → DNS Settings"
    echo "2. Add these CNAME records:"
    echo ""
    echo -e "${BLUE}   Type: CNAME${NC}"
    echo -e "${BLUE}   Host: wallet${NC}"
    echo -e "${BLUE}   Data: cname.vercel-dns.com${NC}"
    echo ""
    echo -e "${BLUE}   Type: CNAME${NC}"
    echo -e "${BLUE}   Host: api${NC}"
    echo -e "${BLUE}   Data: your-railway-service.railway.app${NC}"
    echo ""
    echo "3. Save changes and wait 15-60 minutes for DNS propagation"
    echo ""
    echo "For detailed instructions, see: docs/squarespace-dns-setup.md"
    echo ""
}

print_header() {
    echo -e "${BLUE}================================${NC}"
    echo -e "${BLUE}🌐 Staxs Wallet Domain Verification${NC}"
    echo -e "${BLUE}================================${NC}"
    echo ""
}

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

# Function to check DNS resolution
check_dns() {
    local domain=$1
    local description=$2
    
    print_status "Checking DNS resolution for $domain..."
    
    if host "$domain" >/dev/null 2>&1; then
        local ip=$(host "$domain" | grep "has address" | awk '{print $4}' | head -n1)
        if [ -n "$ip" ]; then
            print_success "$description resolves to $ip"
            return 0
        else
            # Check for CNAME
            local cname=$(host "$domain" | grep "is an alias" | awk '{print $6}' | head -n1)
            if [ -n "$cname" ]; then
                print_success "$description resolves to CNAME: $cname"
                return 0
            fi
        fi
    fi
    
    print_error "$description does not resolve"
    return 1
}

# Function to check HTTP/HTTPS connectivity
check_http() {
    local url=$1
    local description=$2
    local expected_status=${3:-200}
    
    print_status "Testing HTTP connectivity: $url"
    
    # First check if we can connect at all
    if ! curl -s --max-time 10 -I "$url" >/dev/null 2>&1; then
        print_error "Cannot connect to $description"
        return 1
    fi
    
    # Check status code
    local status_code=$(curl -s --max-time 10 -o /dev/null -w "%{http_code}" "$url")
    
    if [ "$status_code" -eq "$expected_status" ]; then
        print_success "$description is responding (HTTP $status_code)"
        return 0
    else
        print_warning "$description returned HTTP $status_code (expected $expected_status)"
        return 1
    fi
}

# Function to check SSL certificate
check_ssl() {
    local domain=$1
    local description=$2
    
    print_status "Checking SSL certificate for $domain..."
    
    if echo | openssl s_client -servername "$domain" -connect "$domain:443" 2>/dev/null | openssl x509 -noout -dates >/dev/null 2>&1; then
        local expiry=$(echo | openssl s_client -servername "$domain" -connect "$domain:443" 2>/dev/null | openssl x509 -noout -enddate | cut -d= -f2)
        print_success "$description has valid SSL certificate (expires: $expiry)"
        return 0
    else
        print_error "$description SSL certificate is invalid or missing"
        return 1
    fi
}

# Function to check CORS
check_cors() {
    local api_url=$1
    local origin=$2
    
    print_status "Checking CORS configuration..."
    
    local response=$(curl -s -H "Origin: https://$origin" \
                         -H "Access-Control-Request-Method: GET" \
                         -H "Access-Control-Request-Headers: Content-Type,Authorization" \
                         -X OPTIONS \
                         "$api_url/api/auth/login" -I 2>/dev/null)
    
    if echo "$response" | grep -q "Access-Control-Allow-Origin"; then
        print_success "CORS is properly configured for $origin"
        return 0
    else
        print_error "CORS not configured for $origin"
        echo "Response headers:"
        echo "$response"
        return 1
    fi
}

# Main verification function
main() {
    print_header
    
    echo "Verifying domains:"
    echo "  Frontend: https://$FRONTEND_DOMAIN"
    echo "  API: https://$API_DOMAIN"
    echo ""
    
    local dns_ok=true
    local http_ok=true
    local ssl_ok=true
    local cors_ok=true
    
    # DNS Resolution Tests
    echo -e "${BLUE}🔍 Step 1: DNS Resolution${NC}"
    if ! check_dns "$FRONTEND_DOMAIN" "Frontend domain"; then
        dns_ok=false
    fi
    if ! check_dns "$API_DOMAIN" "API domain"; then
        dns_ok=false
    fi
    echo ""
    
    # HTTP Connectivity Tests
    echo -e "${BLUE}🌐 Step 2: HTTP Connectivity${NC}"
    if ! check_http "https://$FRONTEND_DOMAIN" "Frontend"; then
        http_ok=false
    fi
    if ! check_http "https://$API_DOMAIN/health" "API Health Check"; then
        http_ok=false
    fi
    echo ""
    
    # SSL Certificate Tests  
    echo -e "${BLUE}🔒 Step 3: SSL Certificates${NC}"
    if ! check_ssl "$FRONTEND_DOMAIN" "Frontend SSL"; then
        ssl_ok=false
    fi
    if ! check_ssl "$API_DOMAIN" "API SSL"; then
        ssl_ok=false
    fi
    echo ""
    
    # CORS Configuration Test
    echo -e "${BLUE}🔗 Step 4: CORS Configuration${NC}"
    if ! check_cors "https://$API_DOMAIN" "$FRONTEND_DOMAIN"; then
        cors_ok=false
    fi
    echo ""
    
    # Summary
    echo -e "${BLUE}📋 Verification Summary${NC}"
    echo "========================"
    
    if [ "$dns_ok" = true ]; then
        print_success "DNS Resolution: All domains resolve correctly"
    else
        print_error "DNS Resolution: Some domains failed to resolve"
    fi
    
    if [ "$http_ok" = true ]; then
        print_success "HTTP Connectivity: All services are responding"
    else
        print_error "HTTP Connectivity: Some services are not responding"
    fi
    
    if [ "$ssl_ok" = true ]; then
        print_success "SSL Certificates: All certificates are valid"
    else
        print_error "SSL Certificates: Some certificates are invalid"
    fi
    
    if [ "$cors_ok" = true ]; then
        print_success "CORS Configuration: Properly configured"
    else
        print_error "CORS Configuration: Needs attention"
    fi
    
    echo ""
    
    if [ "$dns_ok" = true ] && [ "$http_ok" = true ] && [ "$ssl_ok" = true ] && [ "$cors_ok" = true ]; then
        print_success "🎉 All domain verification checks passed!"
        print_success "Your Staxs Wallet is ready for production use!"
        echo ""
        echo "Next steps:"
        echo "1. Test user registration and login"
        echo "2. Verify wallet functionality"
        echo "3. Monitor application logs for any issues"
    else
        print_warning "⚠️  Some verification checks failed."
        echo ""
        echo "Common solutions:"
        echo "1. Wait 24-48 hours for DNS propagation"
        echo "2. Check DNS records in Squarespace"
        echo "3. Verify domain configuration in Vercel/Railway"
        echo "4. Update CORS_ORIGINS environment variable"
    fi
    
    echo ""
    echo "For detailed setup instructions, see: docs/domain-setup-guide.md"
}

# Help function
show_help() {
    echo "Usage: $0 [OPTIONS]"
    echo ""
    echo "Options:"
    echo "  -f, --frontend DOMAIN    Frontend domain (default: wallet.staxs.dev)"
    echo "  -a, --api DOMAIN         API domain (default: api.staxs.dev)"  
    echo "  -h, --help               Show this help message"
    echo ""
    echo "Examples:"
    echo "  $0                                           # Use default domains"
    echo "  $0 -f wallet.mysite.com -a api.mysite.com  # Custom domains"
    echo "  FRONTEND_DOMAIN=wallet.mysite.com $0        # Environment variables"
}

# Parse command line arguments
while [[ $# -gt 0 ]]; do
    case $1 in
        -f|--frontend)
            FRONTEND_DOMAIN="$2"
            shift 2
            ;;
        -a|--api)
            API_DOMAIN="$2"
            shift 2
            ;;
        -h|--help)
            show_help
            exit 0
            ;;
        *)
            echo "Unknown option: $1"
            show_help
            exit 1
            ;;
    esac
done

# Run main function
main