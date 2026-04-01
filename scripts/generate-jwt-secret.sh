#!/bin/bash

# JWT Secret Key Generator for Railway Deployment
# This script generates a secure JWT secret key for production use

echo "🔐 JWT Secret Key Generator for Staxs Wallet"
echo "============================================"
echo ""

# Check if openssl is available
if command -v openssl >/dev/null 2>&1; then
    echo "✅ OpenSSL found - generating secure 64-byte key..."
    JWT_SECRET=$(openssl rand -base64 64 | tr -d '\n')
    echo ""
    echo "🔑 Your JWT Secret Key:"
    echo "JWT_SECRET_KEY=$JWT_SECRET"
    echo ""
    echo "📋 Copy this EXACT value to Railway → Settings → Variables"
    echo "Variable Name: JWT_SECRET_KEY"
    echo "Variable Value: $JWT_SECRET"
    echo ""
    
# Check if node is available
elif command -v node >/dev/null 2>&1; then
    echo "✅ Node.js found - generating secure key..."
    JWT_SECRET=$(node -e "console.log(require('crypto').randomBytes(64).toString('base64'))")
    echo ""
    echo "🔑 Your JWT Secret Key:"
    echo "JWT_SECRET_KEY=$JWT_SECRET"
    echo ""
    echo "📋 Copy this EXACT value to Railway → Settings → Variables"
    echo "Variable Name: JWT_SECRET_KEY"
    echo "Variable Value: $JWT_SECRET"
    echo ""
    
# Check if python is available
elif command -v python3 >/dev/null 2>&1; then
    echo "✅ Python found - generating secure key..."
    JWT_SECRET=$(python3 -c "import secrets, base64; print(base64.b64encode(secrets.token_bytes(64)).decode())")
    echo ""
    echo "🔑 Your JWT Secret Key:"
    echo "JWT_SECRET_KEY=$JWT_SECRET"
    echo ""
    echo "📋 Copy this EXACT value to Railway → Settings → Variables"  
    echo "Variable Name: JWT_SECRET_KEY"
    echo "Variable Value: $JWT_SECRET"
    echo ""

else
    echo "❌ No suitable tool found (openssl, node, or python3 required)"
    echo ""
    echo "🌐 Please use an online generator:"
    echo "1. Visit: https://generate-random.org/api-key-generator?count=1&length=64&type=mixed-numbers-symbols"
    echo "2. Copy the generated key"
    echo "3. Use it as your JWT_SECRET_KEY in Railway"
    echo ""
fi

echo "⚠️  SECURITY NOTES:"
echo "- Keep this key secret and never commit it to git"
echo "- Use a different key for each environment (dev/staging/production)"
echo "- This key should be at least 32 characters long"
echo "- Store it securely in Railway's environment variables only"
echo ""

echo "🚀 Next Steps:"
echo "1. Copy the JWT_SECRET_KEY above"
echo "2. Go to Railway Dashboard → Your API Service → Settings → Variables"
echo "3. Click '+ Add Variable'"
echo "4. Name: JWT_SECRET_KEY"
echo "5. Value: [paste the key above]"
echo "6. Save and wait for automatic redeploy"
echo ""

echo "📖 For complete setup instructions, see: railway-environment-fix.md"