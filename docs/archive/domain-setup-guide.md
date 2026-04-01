# Domain Configuration Guide: Squarespace + Vercel + Railway

This guide will help you configure your Squarespace domain with Vercel (frontend) and Railway (backend API) for the Staxs Wallet application.

## 🌐 Domain Setup Overview

**Assumed Domain Structure:**
- Main site: `staxs.dev` (managed by Squarespace)
- Frontend: `wallet.staxs.dev` → Vercel
- API: `api.staxs.dev` → Railway

## 📋 Prerequisites

Before starting:
- ✅ Domain purchased through Squarespace (`staxs.dev`)
- ✅ Vercel account with staxs-wallet project deployed
- ✅ Railway account with staxs-wallet API deployed
- ✅ Access to Squarespace Domain Settings

---

## 🎯 Step 1: Configure Vercel Custom Domain

### 1.1 Add Domain in Vercel Dashboard

1. **Go to Vercel Dashboard**: https://vercel.com/dashboard
2. **Select your staxs-wallet project**
3. **Go to Settings → Domains**
4. **Add Custom Domain**: `wallet.staxs.dev`
5. **Vercel will provide DNS records** (note these down)

**Expected DNS Records from Vercel:**
```
Type: CNAME
Name: wallet
Value: cname.vercel-dns.com
```

### 1.2 Configure DNS in Squarespace

1. **Login to Squarespace**: https://account.squarespace.com
2. **Go to Settings → Domains**
3. **Click on your domain** (`staxs.dev`)
4. **Go to DNS Settings**
5. **Add Custom Record**:
   ```
   Type: CNAME
   Host: wallet
   Priority: N/A
   Data: cname.vercel-dns.com
   TTL: Auto
   ```

### 1.3 Verify Vercel Domain

1. **Back in Vercel Dashboard**
2. **Check domain status** - should show "Valid Configuration"
3. **Wait 24-48 hours** for full DNS propagation
4. **Test**: Visit `https://wallet.staxs.dev`

---

## 🚀 Step 2: Configure Railway Custom Domain

### 2.1 Add Domain in Railway Dashboard

1. **Go to Railway Dashboard**: https://railway.app/dashboard
2. **Select your staxs-wallet API project**
3. **Go to Settings → Domains**
4. **Add Custom Domain**: `api.staxs.dev`
5. **Railway will provide DNS records** (note these down)

**Expected DNS Records from Railway:**
```
Type: CNAME
Name: api
Value: your-service.railway.app
```

### 2.2 Configure DNS in Squarespace

1. **In Squarespace DNS Settings** (same place as before)
2. **Add Another Custom Record**:
   ```
   Type: CNAME
   Host: api
   Priority: N/A
   Data: [Railway-provided domain]
   TTL: Auto
   ```

### 2.3 Verify Railway Domain

1. **Back in Railway Dashboard**
2. **Check domain status** - should show "Active"
3. **Wait 24-48 hours** for full DNS propagation
4. **Test**: Visit `https://api.staxs.dev/health`

---

## 🔧 Step 3: Update Application Configuration

### 3.1 Update Vercel Environment Variables

**In Vercel Dashboard → Settings → Environment Variables:**

```bash
# Update API base URL to use custom domain
VITE_API_BASE_URL=https://api.staxs.dev

# Keep existing Firebase variables
VITE_FIREBASE_API_KEY=AIzaSyCQSQqBQ0vghR67nKGs8-1oNTyDMu-SfvI
VITE_FIREBASE_PROJECT_ID=staxs-wallet
VITE_FIREBASE_AUTH_DOMAIN=staxs-wallet.firebaseapp.com
VITE_FIREBASE_STORAGE_BUCKET=staxs-wallet.appspot.com
VITE_FIREBASE_MESSAGING_SENDER_ID=your-sender-id
VITE_FIREBASE_APP_ID=your-app-id
```

**After updating → Redeploy** (Vercel will auto-deploy on env change)

### 3.2 Update Railway Environment Variables

**In Railway Dashboard → Settings → Variables:**

```bash
# Update CORS to allow custom frontend domain
CORS_ORIGINS=https://wallet.staxs.dev,https://staxs.dev

# Keep existing variables
JWT_SECRET_KEY=your-super-secure-256-bit-secret-key
JWT_ISSUER=StaxsWallet
JWT_AUDIENCE=StaxsWalletUsers
GOOGLE_CLIENT_ID=your-google-oauth-client-id.apps.googleusercontent.com
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://0.0.0.0:8080
```

**After updating → Railway will auto-redeploy**

---

## ✅ Step 4: Verification & Testing

### 4.1 DNS Propagation Check

**Use online tools to verify DNS:**
- https://dnschecker.org/
- Search for `wallet.staxs.dev` (should point to Vercel)
- Search for `api.staxs.dev` (should point to Railway)

### 4.2 SSL Certificate Verification

**Both Vercel and Railway provide automatic SSL:**
- Frontend: `https://wallet.staxs.dev` (Vercel SSL)
- API: `https://api.staxs.dev` (Railway SSL)

### 4.3 End-to-End Testing

**Run the deployment test script:**
```bash
export RAILWAY_API_URL=https://api.staxs.dev
export VERCEL_FRONTEND_URL=https://wallet.staxs.dev
./scripts/deploy-production.sh
```

### 4.4 Manual Browser Testing

1. **Visit**: `https://wallet.staxs.dev`
2. **Check console** for any CORS errors
3. **Try Google sign-in** to test API connectivity
4. **Verify** all API calls work properly

---

## 🛠️ Troubleshooting Common Issues

### DNS Not Resolving

**Problem**: Domain doesn't resolve after 24+ hours

**Solutions**:
1. **Check TTL settings** in Squarespace (should be Auto or 300)
2. **Verify CNAME records** are exactly as provided by Vercel/Railway
3. **Clear DNS cache**: `sudo dscacheutil -flushcache` (Mac)
4. **Use different DNS server**: Try 8.8.8.8 or 1.1.1.1

### SSL Certificate Errors

**Problem**: "Not secure" or certificate warnings

**Solutions**:
1. **Wait 24-48 hours** for SSL provisioning
2. **Force HTTPS** in Vercel settings
3. **Check domain verification** in Railway/Vercel dashboards

### CORS Errors

**Problem**: API calls blocked by CORS policy

**Solutions**:
1. **Update Railway CORS_ORIGINS**: Include exact domain with https://
2. **No trailing slashes**: `https://wallet.staxs.dev` not `https://wallet.staxs.dev/`
3. **Redeploy Railway** after CORS changes

### Mixed Content Errors

**Problem**: HTTP resources loaded on HTTPS page

**Solutions**:
1. **Check API base URL**: Ensure it's `https://api.staxs.dev`
2. **Update environment variables** in Vercel
3. **Redeploy frontend** after changes

---

## 📋 Final Configuration Checklist

### ✅ Squarespace DNS Records
- [ ] CNAME: `wallet` → `cname.vercel-dns.com`
- [ ] CNAME: `api` → `your-service.railway.app`

### ✅ Vercel Configuration  
- [ ] Custom domain: `wallet.staxs.dev` added and verified
- [ ] Environment variable: `VITE_API_BASE_URL=https://api.staxs.dev`
- [ ] SSL certificate: Active and valid

### ✅ Railway Configuration
- [ ] Custom domain: `api.staxs.dev` added and active  
- [ ] Environment variable: `CORS_ORIGINS=https://wallet.staxs.dev,https://staxs.dev`
- [ ] SSL certificate: Active and valid

### ✅ Testing
- [ ] Frontend loads: `https://wallet.staxs.dev`
- [ ] API responds: `https://api.staxs.dev/health`
- [ ] Google auth works end-to-end
- [ ] No console errors

---

## 🚀 Going Live

Once all checks pass:

1. **Update Firebase OAuth**: Add `wallet.staxs.dev` to authorized domains
2. **Update documentation**: Replace temporary URLs with custom domains  
3. **Monitor logs**: Check Vercel and Railway for any issues
4. **Test thoroughly**: Full user registration and wallet functionality

## 📞 Support

If you encounter issues:

- **Vercel Support**: https://vercel.com/help
- **Railway Support**: https://railway.app/help
- **Squarespace DNS**: https://support.squarespace.com/hc/en-us/articles/360002101888

---

**🎉 Success!** Your Staxs Wallet will be live at `https://wallet.staxs.dev` with API at `https://api.staxs.dev`
