# 🔐 Google OAuth Client ID Setup Guide

You need the Google OAuth Client ID for Railway's `GOOGLE_CLIENT_ID` environment variable. Here's where to find it:

## 🎯 Quick Answer - Where to Get Google Client ID

Your Google Client ID is likely already configured in your Firebase project. You can find it in **2 ways**:

### **Method 1: Firebase Console (Recommended)**
1. Go to https://console.firebase.google.com
2. Select your **staxs-wallet** project
3. Click **Authentication** → **Sign-in method**
4. Find **Google** provider and click **Configure**
5. Look for **Web SDK configuration**
6. Copy the **Client ID** (ends with `.apps.googleusercontent.com`)

### **Method 2: Google Cloud Console (Alternative)**
1. Go to https://console.cloud.google.com
2. Select your **staxs-wallet** project
3. Navigate to **APIs & Services** → **Credentials**
4. Find **OAuth 2.0 Client IDs**
5. Copy the **Client ID** for your web application

---

## 📋 Step-by-Step: Firebase Console Method

### Step 1: Access Firebase Console
1. Visit https://console.firebase.google.com
2. Sign in with your Google account
3. Click on **staxs-wallet** project

### Step 2: Navigate to Authentication
1. In the left sidebar, click **Authentication**
2. Click **Sign-in method** tab
3. You should see **Google** as an enabled provider

### Step 3: Get the Client ID
1. Click on **Google** provider to configure it
2. In the popup/page, look for **Web SDK configuration**
3. Find the field labeled **Client ID**
4. It looks like: `123456789-abcdefghijk.apps.googleusercontent.com`
5. **Copy this entire string**

---

## 🆔 What the Google Client ID Looks Like

**Format:** `{numbers}-{random-string}.apps.googleusercontent.com`

**Example:** `1021383633830-abc123def456ghi789jkl012mno345pqr.apps.googleusercontent.com`

**Your Project Info (from Firebase config):**
- Project ID: `staxs-wallet`
- Sender ID: `1021383633830`
- Your Client ID likely starts with: `1021383633830-`

---

## 🔧 If You Can't Find the Client ID

### Option A: Check Firebase Project Settings
1. Firebase Console → **Project Settings** (gear icon)
2. Scroll down to **Your apps** section
3. Click on your web app
4. Look for **Firebase SDK snippet** → **Config**
5. Client ID might be listed there

### Option B: Create New OAuth Credentials
If for some reason the Client ID doesn't exist:

1. **Go to Google Cloud Console**: https://console.cloud.google.com
2. **Select Project**: staxs-wallet
3. **Enable APIs**: 
   - Go to APIs & Services → Library
   - Search for "Google+ API" and enable it
4. **Create Credentials**:
   - Go to APIs & Services → Credentials
   - Click **+ Create Credentials** → **OAuth client ID**
   - Application type: **Web application**
   - Name: `Staxs Wallet Web App`
   - Authorized origins: 
     - `https://localhost:3000` (development)
     - `https://your-vercel-app.vercel.app` (production)
     - `https://wallet.staxs.dev` (custom domain)
   - Click **Create**
5. **Copy the Client ID** from the popup

---

## 🚀 How to Use the Client ID

### For Railway Environment Variable:
```bash
GOOGLE_CLIENT_ID=1021383633830-your-actual-client-id-here.apps.googleusercontent.com
```

### For Firebase Web App:
The Client ID is automatically used by Firebase SDK when users click "Sign in with Google"

---

## ✅ Testing Your Google Client ID

### Method 1: Check Firebase Authentication
1. Run your frontend locally: `npm run dev`
2. Try to sign in with Google
3. If it works, your Client ID is correct

### Method 2: API Testing
Once you set the `GOOGLE_CLIENT_ID` in Railway:
1. Get a Google ID token from your frontend
2. Send it to `/api/auth/google` endpoint
3. If it validates, the Client ID is working

---

## 🔒 Security Notes

### Authorized Origins
Make sure your Google OAuth client has these authorized origins:
- `http://localhost:3000` (for local development)
- `https://your-vercel-app.vercel.app` (your Vercel deployment)
- `https://wallet.staxs.dev` (your custom domain)

### Client ID vs Client Secret
- **Client ID**: Public, safe to use in frontend code
- **Client Secret**: Private, only for server-side (you don't need this for Firebase)

---

## 🆘 Troubleshooting

### "Client ID not found" Error
- Double-check you copied the complete ID including `.apps.googleusercontent.com`
- Verify the Firebase project is the correct one
- Make sure Google sign-in is enabled in Firebase Authentication

### "Unauthorized origin" Error
- Add your domain to authorized origins in Google Cloud Console
- Include both `http://localhost:3000` and your production domains

### Firebase vs Google Cloud Console Mismatch
- Both should show the same Client ID
- If they don't match, use the one from Firebase Console
- Firebase automatically manages the Google Cloud OAuth settings

---

## 📝 Quick Checklist

To get your Google Client ID:
- [ ] Go to Firebase Console → staxs-wallet project
- [ ] Authentication → Sign-in method → Google
- [ ] Copy the Client ID (format: `numbers-string.apps.googleusercontent.com`)
- [ ] Add to Railway as `GOOGLE_CLIENT_ID` environment variable
- [ ] Test Google sign-in works

**Most likely location:** Firebase Console → Authentication → Sign-in method → Google provider configuration

---

**🎯 Expected Result:** You should find a Client ID that starts with `1021383633830-` (based on your Firebase config)
