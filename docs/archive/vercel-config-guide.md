# Vercel Configuration for Staxs Wallet

## Step-by-Step Vercel Setup

### 1. Import Project
- Go to https://vercel.com/dashboard
- Click "Add New..." > "Project"
- Import from GitHub: `staxs-wallet`

### 2. Configure Build Settings
```
Framework Preset: Vite (auto-detected)
Root Directory: apps/web
Build Command: npm run build
Output Directory: dist
Install Command: npm install
Development Command: npm run dev
```

### 3. Important Settings
- ✅ **Check "Include files outside the root directory in the Build Step"**
- ✅ **Check "Skip deployments when there are no changes to the root directory"** (optional, saves build minutes)

### 4. Environment Variables
Add these in Vercel Dashboard > Project > Settings > Environment Variables:

**Production Environment:**
```bash
VITE_API_BASE_URL=https://your-railway-app.railway.app
VITE_FIREBASE_API_KEY=your-firebase-api-key
VITE_FIREBASE_AUTH_DOMAIN=your-project.firebaseapp.com
VITE_FIREBASE_PROJECT_ID=your-project-id
VITE_FIREBASE_STORAGE_BUCKET=your-project.appspot.com
VITE_FIREBASE_MESSAGING_SENDER_ID=123456789
VITE_FIREBASE_APP_ID=1:123456789:web:abcdef123456
```

**Preview Environment (same values):**
- Copy all production variables to Preview

**Development Environment (for local testing):**
```bash
VITE_API_BASE_URL=http://localhost:5200
# Same Firebase config as production (Firebase works for both)
```

### 5. Deployment Settings
- **Git Branch**: `main` (production deployments)
- **Preview Branches**: All branches (for PR previews)

### 6. Custom Domain (after purchase)
- Go to Project Settings > Domains
- Add domain: `wallet.staxs.dev`
- Follow Vercel's DNS instructions

## Troubleshooting

### Build Fails with "Cannot find package.json"
- Ensure Root Directory is set to `apps/web`
- Ensure "Include files outside root directory" is checked

### Build Succeeds but App Won't Load
- Check environment variables are set
- Verify VITE_ prefix on all environment variables
- Check browser console for errors

### API Calls Fail
- Verify VITE_API_BASE_URL points to your Railway backend
- Check CORS configuration in Railway backend
- Test API health endpoint directly

## Verification Steps

After deployment:
1. ✅ Frontend loads at your Vercel URL
2. ✅ Environment variables visible in browser dev tools (Network tab)
3. ✅ API calls work (check Network tab in dev tools)
4. ✅ Firebase auth works (Google login button functional)
