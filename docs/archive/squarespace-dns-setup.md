# 🌐 Squarespace DNS Setup for Staxs Wallet

This guide shows you exactly how to configure DNS records in Squarespace to point your custom domains to Railway (API) and Vercel (frontend).

## 🎯 Domain Setup Overview

**Your Domain Structure:**
- **Main Domain**: `staxs.dev` (managed by Squarespace)
- **Frontend Subdomain**: `wallet.staxs.dev` → Points to Vercel
- **API Subdomain**: `api.staxs.dev` → Points to Railway

## 📋 Prerequisites - Get Your Target URLs First

Before configuring DNS, you need the target URLs from Railway and Vercel:

### 🚂 Step 1: Get Your Railway API URL
1. Go to Railway Dashboard: https://railway.app/dashboard
2. Click on your **staxs-wallet** project
3. Click on your **API service**
4. Look for the **public URL** (usually shown at the top)
5. Format: `https://staxs-wallet-production-abc123.railway.app`
6. **Copy this URL** - you'll need it for DNS setup

### ▲ Step 2: Get Your Vercel Frontend URL  
1. Go to Vercel Dashboard: https://vercel.com/dashboard
2. Click on your **staxs-wallet** project
3. Look for the **Deployment URL**
4. Format: `https://staxs-wallet-git-main-username.vercel.app`
5. **Copy this URL** - you'll need it for DNS setup

---

## 🔧 Squarespace DNS Configuration

### 🌐 Step 1: Access Squarespace Domain Settings

1. **Login to Squarespace**: https://account.squarespace.com
2. **Go to Domains**: Click "Settings" → "Domains"
3. **Select Your Domain**: Click on `staxs.dev`
4. **Open DNS Settings**: Click "DNS Settings" or "Advanced Settings"

### 📝 Step 2: Add DNS Records

You'll add 2 CNAME records for your subdomains:

#### 🔗 Record 1: Frontend (wallet.staxs.dev → Vercel)

1. **Click "Add Record"** or "+"
2. **Type**: `CNAME`
3. **Host**: `wallet`
4. **Data/Target**: `cname.vercel-dns.com`
5. **TTL**: `Auto` or `300` (5 minutes)
6. **Click "Save"**

#### 🔗 Record 2: API (api.staxs.dev → Railway)

1. **Click "Add Record"** or "+"
2. **Type**: `CNAME`
3. **Host**: `api`
4. **Data/Target**: Extract from your Railway URL
   - If Railway URL is: `https://staxs-wallet-production-abc123.railway.app`
   - Use: `staxs-wallet-production-abc123.railway.app`
   - (Remove `https://` but keep the rest)
5. **TTL**: `Auto` or `300` (5 minutes)  
6. **Click "Save"**

### 📋 Your DNS Records Should Look Like:

```
Type    Host     Data/Target                    TTL
CNAME   wallet   cname.vercel-dns.com          Auto
CNAME   api      your-railway-service.railway.app   Auto
```

---

## ▲ Vercel Custom Domain Setup

### Step 1: Add Custom Domain in Vercel
1. Go to Vercel Dashboard → Your Project
2. Click **"Settings"** → **"Domains"**
3. Click **"Add Domain"**
4. Enter: `wallet.staxs.dev`
5. Click **"Add"**

### Step 2: Verify DNS Configuration
1. Vercel will check your DNS records
2. Status should show **"Valid Configuration"**
3. SSL certificate will be automatically provisioned

---

## 🚂 Railway Custom Domain Setup

### Step 1: Add Custom Domain in Railway
1. Go to Railway Dashboard → Your API Service
2. Click **"Settings"** → **"Domains"**
3. Click **"Custom Domain"**
4. Enter: `api.staxs.dev`
5. Click **"Add Domain"**

### Step 2: Verify Domain Connection
1. Railway will verify the DNS record
2. Status should show **"Active"**
3. SSL certificate will be automatically provisioned

---

## ⏰ DNS Propagation & Testing

### Step 1: Wait for DNS Propagation
- **Typical Time**: 15 minutes to 2 hours
- **Maximum Time**: 24-48 hours
- **Check Status**: Use online DNS checkers

### Step 2: Test DNS Resolution
```bash
# Test frontend DNS
nslookup wallet.staxs.dev

# Test API DNS  
nslookup api.staxs.dev

# Or use online tools:
# https://dnschecker.org/
```

### Step 3: Test HTTPS Endpoints
```bash
# Test frontend (should load your app)
curl -I https://wallet.staxs.dev

# Test API health check
curl https://api.staxs.dev/health
```

---

## 🛠️ Update Application Configuration

### Step 1: Update Vercel Environment Variables
1. Vercel Dashboard → Settings → Environment Variables
2. Update **VITE_API_BASE_URL**:
```bash
VITE_API_BASE_URL=https://api.staxs.dev
```
3. **Redeploy** your Vercel app

### Step 2: Update Railway CORS Configuration
1. Railway Dashboard → API Service → Variables  
2. Update **CORS_ORIGINS**:
```bash
CORS_ORIGINS=https://wallet.staxs.dev,https://staxs.dev
```
3. Railway will auto-redeploy

---

## 🔍 Troubleshooting Common Issues

### Issue 1: "Domain not found" / DNS not resolving
**Solutions:**
- Wait longer (up to 24 hours for full propagation)
- Check DNS records are exactly correct
- Use `nslookup` or online DNS checker tools
- Verify TTL is set to Auto or low value (300)

### Issue 2: "SSL Certificate Error" / "Not Secure"
**Solutions:**
- Wait 10-30 minutes for SSL provisioning
- Check domain is correctly added in Vercel/Railway
- Verify DNS records point to correct targets

### Issue 3: "CORS Error" after domain setup
**Solutions:**
- Update CORS_ORIGINS in Railway to include new domain
- Ensure no trailing slashes in CORS configuration
- Redeploy Railway service after CORS changes

### Issue 4: Vercel shows "Invalid Configuration"
**Solutions:**
- Double-check CNAME record: `wallet` → `cname.vercel-dns.com`
- Remove and re-add the domain in Vercel if needed
- Check Squarespace DNS propagation

---

## ✅ Final Verification Checklist

### DNS Records in Squarespace:
- [ ] CNAME: `wallet` → `cname.vercel-dns.com`
- [ ] CNAME: `api` → `your-service.railway.app`
- [ ] Both records show "Active" or "Saved" status

### Vercel Configuration:
- [ ] Custom domain `wallet.staxs.dev` added and verified
- [ ] SSL certificate shows "Valid"
- [ ] Environment variable updated: `VITE_API_BASE_URL=https://api.staxs.dev`

### Railway Configuration:
- [ ] Custom domain `api.staxs.dev` added and active
- [ ] SSL certificate provisioned
- [ ] CORS updated: `CORS_ORIGINS=https://wallet.staxs.dev`

### End-to-End Testing:
- [ ] `https://wallet.staxs.dev` loads your frontend
- [ ] `https://api.staxs.dev/health` returns healthy status
- [ ] No CORS errors in browser console
- [ ] Google authentication works (if configured)

---

## 🎉 Success! Your Custom Domains Are Live

Once all steps are complete:
- **Frontend**: https://wallet.staxs.dev
- **API**: https://api.staxs.dev
- **Health Check**: https://api.staxs.dev/health
- **API Docs**: https://api.staxs.dev/swagger

Your Staxs Wallet is now running on production domains with SSL certificates!
