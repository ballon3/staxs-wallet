#!/bin/bash

# Staxs Wallet Deployment Test Script
set -e

echo "🧪 Testing Staxs Wallet Deployment..."

# Configuration
FRONTEND_URL="https://wallet.staxs.dev"  # Update with your domain
API_URL="https://api.staxs.dev"          # Update with your domain

# Test API Health
echo "1. Testing API Health..."
if curl -f "$API_URL/health" > /dev/null 2>&1; then
    echo "✅ API Health check passed"
else
    echo "❌ API Health check failed"
    exit 1
fi

# Test Frontend Load
echo "2. Testing Frontend..."
if curl -f "$FRONTEND_URL" > /dev/null 2>&1; then
    echo "✅ Frontend loads successfully"
else
    echo "❌ Frontend failed to load"
    exit 1
fi

# Test API Endpoints (no auth required)
echo "3. Testing API Endpoints..."

# Test CORS
echo "Testing CORS..."
CORS_RESULT=$(curl -H "Origin: $FRONTEND_URL" \
     -H "Access-Control-Request-Method: POST" \
     -H "Access-Control-Request-Headers: X-Requested-With" \
     -X OPTIONS \
     "$API_URL/api/auth/register" \
     -s -o /dev/null -w "%{http_code}")

if [ "$CORS_RESULT" = "200" ]; then
    echo "✅ CORS configured correctly"
else
    echo "⚠️  CORS may need adjustment (got $CORS_RESULT)"
fi

echo ""
echo "🎉 Deployment test complete!"
echo ""
echo "Next steps:"
echo "1. Test user registration: $FRONTEND_URL/register"
echo "2. Test Google login: $FRONTEND_URL/login"  
echo "3. Test admin panel: $FRONTEND_URL/admin (admin@staxs.dev)"
echo ""
echo "API Documentation: $API_URL/swagger"
echo "Health Check: $API_URL/health"