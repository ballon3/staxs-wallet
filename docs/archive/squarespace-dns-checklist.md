# 📋 Squarespace DNS Setup Checklist

Quick reference guide for setting up DNS records in Squarespace to connect your custom domains.

## 🎯 Before You Start - Get These URLs

### From Railway (API Backend):
1. Railway Dashboard → staxs-wallet project → API service
2. Copy the public URL: `https://your-service.railway.app`
3. **Remove https:// for DNS record**: `your-service.railway.app`

### From Vercel (Frontend):
- DNS Target is always: `cname.vercel-dns.com` (fixed for all Vercel projects)

---

## 🌐 Squarespace DNS Records to Add

### Access Squarespace DNS:
`Squarespace Account → Settings → Domains → staxs.dev → DNS Settings`

### Record 1: Frontend Domain
```
Type: CNAME
Host: wallet
Data: cname.vercel-dns.com
TTL: Auto (or 300)
```

### Record 2: API Domain  
```
Type: CNAME
Host: api
Data: your-actual-railway-service.railway.app
TTL: Auto (or 300)
```

---

## ✅ Step-by-Step Checklist

### □ Step 1: Railway URL Collection
- [ ] Found Railway service URL in dashboard
- [ ] Copied URL without `https://` prefix
- [ ] Format looks like: `service-name-production-abc123.railway.app`

### □ Step 2: Squarespace DNS Configuration
- [ ] Logged into Squarespace account
- [ ] Navigated to Domains → staxs.dev → DNS Settings
- [ ] Added CNAME record: `wallet` → `cname.vercel-dns.com`
- [ ] Added CNAME record: `api` → `[your-railway-url]`
- [ ] Saved DNS changes

### □ Step 3: Platform Domain Configuration
**Vercel:**
- [ ] Added custom domain: `wallet.staxs.dev`
- [ ] Verified DNS configuration shows "Valid"
- [ ] SSL certificate auto-provisioned

**Railway:**
- [ ] Added custom domain: `api.staxs.dev`
- [ ] Verified domain status shows "Active"
- [ ] SSL certificate auto-provisioned

### □ Step 4: Application Configuration Update
**Vercel Environment Variables:**
- [ ] Updated `VITE_API_BASE_URL=https://api.staxs.dev`
- [ ] Redeployed Vercel application

**Railway Environment Variables:**
- [ ] Updated `CORS_ORIGINS=https://wallet.staxs.dev,https://staxs.dev`
- [ ] Railway auto-redeployed

### □ Step 5: DNS Propagation & Testing
- [ ] Waited 15+ minutes for DNS propagation
- [ ] Tested: `nslookup wallet.staxs.dev`
- [ ] Tested: `nslookup api.staxs.dev`
- [ ] Verified: `https://wallet.staxs.dev` loads frontend
- [ ] Verified: `https://api.staxs.dev/health` returns healthy

---

## 🚨 Common Mistakes to Avoid

### ❌ Wrong DNS Record Format:
```
# WRONG - Don't include https://
Host: api
Data: https://your-service.railway.app

# CORRECT - Domain only
Host: api  
Data: your-service.railway.app
```

### ❌ Wrong CNAME Host Values:
```
# WRONG - Don't use full domain
Host: wallet.staxs.dev

# CORRECT - Use subdomain only  
Host: wallet
```

### ❌ Wrong Vercel CNAME Target:
```
# WRONG - Don't use your specific Vercel URL
Data: your-app.vercel.app

# CORRECT - Use Vercel's DNS endpoint
Data: cname.vercel-dns.com
```

---

## ⏰ Expected Timeline

- **DNS Record Setup**: 5 minutes
- **DNS Propagation**: 15 minutes - 2 hours
- **SSL Certificate**: 10-30 minutes after DNS propagation
- **Full Setup**: 1-3 hours total

---

## 🔍 Verification Commands

### Test DNS Resolution:
```bash
# Should return CNAME records
dig wallet.staxs.dev
dig api.staxs.dev

# Or use nslookup
nslookup wallet.staxs.dev
nslookup api.staxs.dev
```

### Test HTTPS Endpoints:
```bash
# Frontend should return HTML
curl -I https://wallet.staxs.dev

# API should return JSON health status  
curl https://api.staxs.dev/health

# Should return: {"status":"Healthy","timestamp":"..."}
```

### Run Complete Domain Test:
```bash
./scripts/verify-domains.sh
```

---

## 📞 Support Resources

- **Squarespace DNS Help**: https://support.squarespace.com/hc/en-us/articles/360002101888
- **Vercel Custom Domains**: https://vercel.com/docs/concepts/projects/custom-domains
- **Railway Custom Domains**: https://railway.app/help/deployment/custom-domains
- **DNS Checker Tool**: https://dnschecker.org/

---

## 🎉 Success Indicators

When everything is working:
- ✅ `wallet.staxs.dev` loads your Staxs Wallet frontend
- ✅ `api.staxs.dev/health` returns healthy status
- ✅ Browser shows secure (🔒) SSL certificates
- ✅ No CORS errors in browser console
- ✅ Google authentication works end-to-end

**Your Staxs Wallet is now live on production domains!**
