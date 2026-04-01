#!/bin/bash

# Railway Service URL Finder
# This script helps you locate your Railway service URL for DNS configuration

echo "🔍 Railway Service URL Finder"
echo "============================"
echo ""

# Colors
GREEN='\033[0;32m'
BLUE='\033[0;34m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m'

echo -e "${BLUE}🚂 Finding Your Railway Service URL${NC}"
echo ""
echo "Your Railway service URL is needed for DNS configuration."
echo "Here are several ways to find it:"
echo ""

echo -e "${YELLOW}Method 1: Railway Dashboard - Service Overview${NC}"
echo "1. Go to: https://railway.app/dashboard"
echo "2. Click on your 'staxs-wallet' project"
echo "3. Click on your API service (the .NET application)"
echo "4. Look for a URL displayed at the top of the service page"
echo "5. Format: https://service-name-production-abc123.railway.app"
echo ""

echo -e "${YELLOW}Method 2: Railway Dashboard - Settings → Domains${NC}"
echo "1. In your Railway API service"
echo "2. Click 'Settings' → 'Domains'"
echo "3. Look for 'Railway Provided Domain' or 'Default Domain'"
echo "4. Copy the full URL shown"
echo ""

echo -e "${YELLOW}Method 3: Railway Dashboard - Deployments${NC}"
echo "1. In your Railway API service"
echo "2. Click 'Deployments' tab"
echo "3. Click on the latest successful deployment"
echo "4. Look for 'Service URL' or 'Public URL'"
echo ""

echo -e "${YELLOW}Method 4: Check Railway Logs${NC}"
echo "1. In your Railway API service"
echo "2. Click 'Logs' tab"
echo "3. Look for lines mentioning the service URL"
echo "4. Format: 'Now listening on: https://...' or similar"
echo ""

echo -e "${RED}If You Can't Find the URL:${NC}"
echo "Your Railway service might not have a public URL assigned."
echo "This can happen if:"
echo "• The service failed to deploy"
echo "• Railway hasn't assigned a domain yet"
echo "• The service is still building"
echo ""

echo -e "${GREEN}What the URL Should Look Like:${NC}"
echo "✅ Full URL: https://staxs-wallet-production-abc123.railway.app"
echo "✅ For DNS:  staxs-wallet-production-abc123.railway.app (remove https://)"
echo ""

echo -e "${BLUE}🔧 Alternative: Test Railway Service First${NC}"
echo ""
echo "If you can't find the URL, let's check if your service is running:"
echo ""
echo "1. Railway Dashboard → API Service → Logs"
echo "2. Look for these SUCCESS messages:"
echo "   ✅ 'Application started. Press Ctrl+C to shut down'"
echo "   ✅ 'Now listening on: http://0.0.0.0:8080'"
echo "   ✅ 'Database migration completed'"
echo ""
echo "3. If you see ERROR messages instead:"
echo "   ❌ Check environment variables (JWT_SECRET_KEY, DATABASE_URL)"
echo "   ❌ Verify PostgreSQL service is connected"
echo "   ❌ Review railway-environment-fix.md guide"
echo ""

echo -e "${GREEN}✅ Once You Find the Railway URL:${NC}"
echo ""
echo "1. Copy the full URL (e.g., https://service-name.railway.app)"
echo "2. Remove 'https://' for DNS record (e.g., service-name.railway.app)"
echo "3. Use in Squarespace DNS:"
echo "   Type: CNAME"
echo "   Host: api"
echo "   Data: service-name.railway.app"
echo ""

echo -e "${BLUE}📖 Need Help?${NC}"
echo "• Full DNS guide: docs/squarespace-dns-setup.md"
echo "• Railway troubleshooting: railway-environment-fix.md"
echo "• Database setup: railway-database-connection.md"