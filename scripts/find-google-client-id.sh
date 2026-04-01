#!/bin/bash

# Google Client ID Finder for Staxs Wallet
# This script helps you locate your Google OAuth Client ID

echo "🔍 Google Client ID Finder for Staxs Wallet"
echo "============================================"
echo ""

# Colors
GREEN='\033[0;32m'
BLUE='\033[0;34m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m'

echo -e "${BLUE}📋 Your Firebase Project Info:${NC}"
echo "Project ID: staxs-wallet"
echo "Sender ID: 1021383633830"
echo "Expected Client ID format: 1021383633830-[random-string].apps.googleusercontent.com"
echo ""

echo -e "${YELLOW}🔍 Where to Find Your Google Client ID:${NC}"
echo ""

echo -e "${GREEN}Method 1: Firebase Console (Recommended)${NC}"
echo "1. Go to: https://console.firebase.google.com"
echo "2. Select project: 'staxs-wallet'"
echo "3. Click: Authentication → Sign-in method"
echo "4. Click on 'Google' provider"
echo "5. Look for 'Web SDK configuration' section"
echo "6. Copy the Client ID (ends with .apps.googleusercontent.com)"
echo ""

echo -e "${GREEN}Method 2: Google Cloud Console${NC}"
echo "1. Go to: https://console.cloud.google.com"
echo "2. Select project: 'staxs-wallet'"  
echo "3. Navigate to: APIs & Services → Credentials"
echo "4. Look for 'OAuth 2.0 Client IDs'"
echo "5. Copy the Client ID for your web application"
echo ""

echo -e "${GREEN}Method 3: Firebase Project Settings${NC}"
echo "1. Firebase Console → Project Settings (gear icon)"
echo "2. Scroll to 'Your apps' section"
echo "3. Click on your web app"
echo "4. Check 'Firebase SDK snippet' → 'Config'"
echo "5. Look for Client ID information"
echo ""

echo -e "${BLUE}📝 What to do with the Client ID:${NC}"
echo "1. Copy the complete Client ID (including .apps.googleusercontent.com)"
echo "2. Go to Railway Dashboard → Your API Service → Settings → Variables"  
echo "3. Add new variable:"
echo "   Name: GOOGLE_CLIENT_ID"
echo "   Value: [your-client-id].apps.googleusercontent.com"
echo "4. Save and wait for Railway to redeploy"
echo ""

echo -e "${YELLOW}⚠️  Security Checklist:${NC}"
echo "Make sure your Google OAuth client allows these origins:"
echo "• http://localhost:3000 (for development)"
echo "• https://your-vercel-app.vercel.app (your deployment)"
echo "• https://wallet.staxs.dev (your custom domain)"
echo ""

echo -e "${RED}🆘 If you can't find the Client ID:${NC}"
echo "The Google Client ID might not be set up yet. This means:"
echo "1. Google OAuth won't work until you set it up"
echo "2. You can skip this for now - other features will still work"
echo "3. Users can still register/login with email/password"
echo "4. Set up Google OAuth later when needed"
echo ""

echo -e "${GREEN}✅ For now, you can continue Railway deployment without GOOGLE_CLIENT_ID${NC}"
echo "The essential variables are:"
echo "• JWT_SECRET_KEY (already generated for you)"
echo "• ASPNETCORE_ENVIRONMENT=Production"
echo "• ASPNETCORE_URLS=http://0.0.0.0:8080"
echo "• CORS_ORIGINS=https://your-vercel-app.vercel.app"
echo ""

echo "📖 For detailed setup instructions, see: docs/google-oauth-setup.md"