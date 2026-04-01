# 🚀 Railway Environment Variables Fix

The Railway deployment is failing because required environment variables are not configured. Here's how to fix it:

## ❌ Current Error
```
JWT_SECRET_KEY environment variable is required
```

## ✅ Solution: Configure Environment Variables in Railway

### Step 1: Access Railway Dashboard
1. Go to https://railway.app/dashboard
2. Select your **staxs-wallet** project
3. Click on your **API service** (the one that's failing)
4. Go to **Settings** → **Variables**

### Step 2: Add Required Environment Variables

Click **+ Add Variable** for each of these:

#### 🔐 **JWT Configuration (REQUIRED)**
```bash
JWT_SECRET_KEY=your-super-secure-256-bit-secret-key-here-make-it-really-long-and-random-at-least-32-characters
JWT_ISSUER=StaxsWallet
JWT_AUDIENCE=StaxsWalletUsers
JWT_EXPIRES_IN_MINUTES=60
```

#### 🌐 **ASP.NET Core Configuration (REQUIRED)**
```bash
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://0.0.0.0:8080
```

#### 🔗 **CORS Configuration (REQUIRED)**
```bash
CORS_ORIGINS=https://your-vercel-app.vercel.app,https://wallet.staxs.dev
```

#### 🔑 **Google OAuth (OPTIONAL but recommended)**
```bash
GOOGLE_CLIENT_ID=your-google-oauth-client-id.apps.googleusercontent.com
```

#### 💰 **CoinGecko API (OPTIONAL)**
```bash
COINGECKO_API_KEY=your-coingecko-api-key-if-you-have-one
```

### Step 3: Generate a Secure JWT Secret

**Option A: Use OpenSSL (recommended)**
```bash
openssl rand -base64 64
```

**Option B: Use Node.js**
```bash
node -e "console.log(require('crypto').randomBytes(64).toString('base64'))"
```

**Option C: Use online generator**
- Go to https://generate-random.org/api-key-generator?count=1&length=64&type=mixed-numbers-symbols
- Copy the generated key

### Step 4: Update CORS_ORIGINS
Replace `https://your-vercel-app.vercel.app` with your actual Vercel URL:
- Find your Vercel URL in Vercel Dashboard → Your Project → Visit
- Format: `https://staxs-wallet-git-main-yourname.vercel.app` or your custom domain

### Step 5: Deploy Changes
After adding all variables:
1. Railway will automatically redeploy
2. Wait 2-3 minutes for deployment
3. Check the logs for "Application started" message

---

## 📋 Complete Environment Variables Checklist

Copy these into Railway → Settings → Variables:

```bash
# REQUIRED - JWT Configuration
JWT_SECRET_KEY=<your-64-character-random-string>
JWT_ISSUER=StaxsWallet
JWT_AUDIENCE=StaxsWalletUsers
JWT_EXPIRES_IN_MINUTES=60

# REQUIRED - ASP.NET Configuration  
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://0.0.0.0:8080

# REQUIRED - CORS (update with your actual frontend URL)
CORS_ORIGINS=https://your-actual-vercel-app.vercel.app

# OPTIONAL - Google OAuth
GOOGLE_CLIENT_ID=your-google-client-id.apps.googleusercontent.com

# OPTIONAL - CoinGecko API
COINGECKO_API_KEY=your-api-key

# AUTO-CONFIGURED by Railway PostgreSQL
# DATABASE_URL=postgresql://... (Railway sets this automatically)
# POSTGRES_HOST=... (Railway sets this automatically)
# POSTGRES_PORT=... (Railway sets this automatically)  
# POSTGRES_DB=... (Railway sets this automatically)
# POSTGRES_USER=... (Railway sets this automatically)
# POSTGRES_PASSWORD=... (Railway sets this automatically)
```

---

## 🔍 Verification Steps

### Step 1: Check Railway Logs
1. In Railway Dashboard → Your API Service
2. Click **View Logs**
3. Look for: `Application started. Press Ctrl+C to shut down.`
4. Should NOT see: `JWT_SECRET_KEY environment variable is required`

### Step 2: Test Health Endpoint
```bash
curl https://your-railway-service.railway.app/health
```
Should return: `{"status":"Healthy","timestamp":"..."}` 

### Step 3: Test API Documentation
```bash
curl https://your-railway-service.railway.app/swagger/index.html
```
Should return HTML for Swagger UI

---

## 🚨 Security Notes

### JWT_SECRET_KEY Requirements:
- ✅ At least 32 characters long
- ✅ Random and unpredictable
- ✅ Base64 encoded (recommended)
- ❌ Don't use dictionary words
- ❌ Don't use predictable patterns

### Example of GOOD JWT secret:
```
K8mF9nP2xQ4vW7zB3cV6gH1jL5sD8fG0kM9rN2tY5uI8oE3wA6bC9xV2mS5fL0nK
```

### Example of BAD JWT secret:
```
mysecretkey123  (too short, predictable)
```

---

## 🛠️ Still Having Issues?

### Check Railway Service Logs
Look for these specific errors:
- `JWT_SECRET_KEY environment variable is required` → Add the JWT_SECRET_KEY variable
- `Database connection failed` → Check if PostgreSQL service is running
- `CORS error` → Update CORS_ORIGINS with your frontend URL

### Railway Console Commands
If you need to check environment variables:
1. Railway Dashboard → Your Service → Settings → Variables
2. Verify all required variables are listed
3. Click **Redeploy** if you made changes

### Emergency Rollback
If deployment still fails:
1. Check previous successful deployment logs
2. Compare environment variables
3. Revert any recent changes to code
4. Contact Railway support if needed

---

## ✅ Success Indicators

When everything is working:
- ✅ Railway logs show "Application started"
- ✅ Health endpoint returns 200 OK
- ✅ No JWT_SECRET_KEY errors
- ✅ Swagger UI loads correctly
- ✅ Database connections work

**Next Step**: Once this is fixed, your Railway API will be ready for frontend integration!
