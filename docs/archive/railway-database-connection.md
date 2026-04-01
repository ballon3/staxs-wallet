# 🎯 Railway Database Connection Guide

Let's get your Railway PostgreSQL database properly connected to your API service.

## 🔍 Step 1: Check Your Railway Project Setup

### Access Your Railway Dashboard
1. Go to: https://railway.app/dashboard
2. Find your **staxs-wallet** project
3. Click on it to open the project

### What You Should See
Your project should have **2 services**:
- 🔗 **API Service** (your .NET application)
- 🗄️ **PostgreSQL** (database service)

## 🗄️ Step 2: Add PostgreSQL Service (If Missing)

If you only see 1 service (just your API), you need to add PostgreSQL:

### Add PostgreSQL Database
1. In your Railway project dashboard
2. Click **"+ New Service"**
3. Select **"Database"**
4. Choose **"PostgreSQL"**
5. Click **"Deploy PostgreSQL"**
6. Wait 2-3 minutes for deployment

✅ **Result**: You should now see both services in your project

## 🔌 Step 3: Connect Services & Get Database Variables

### Method A: Automatic Connection (Recommended)
1. Go to your **API Service**
2. Click **Settings** → **Variables**  
3. Click **"+ Variable Reference"**
4. Select your **PostgreSQL** service
5. Choose **DATABASE_URL**
6. Click **"Add Reference"**

### Method B: Manual Connection (If Needed)
1. Click on your **PostgreSQL** service
2. Go to **"Variables"** tab
3. Copy the **DATABASE_URL** value
4. Go to your **API Service** → **Settings** → **Variables**
5. Click **"+ Add Variable"**
6. Name: `DATABASE_URL`
7. Value: [paste the copied DATABASE_URL]

## 📋 Step 4: Verify Database Connection Variables

In your **API Service** → Settings → Variables, you should see:

### Required Database Variable:
```bash
DATABASE_URL=postgresql://postgres:GENERATED_PASSWORD@HOST.railway.internal:5432/railway
```

### Optional (Auto-Generated) Variables:
```bash
POSTGRES_HOST=HOST.railway.internal
POSTGRES_PORT=5432
POSTGRES_DB=railway
POSTGRES_USER=postgres
POSTGRES_PASSWORD=GENERATED_PASSWORD
```

## 🚀 Step 5: Deploy & Test

### Railway Will Auto-Deploy
After adding the DATABASE_URL variable:
1. Railway automatically redeploys your API
2. Watch the **"Deployments"** tab
3. Status should change: Building → Success

### Check Deployment Logs
1. Go to API Service → **"Logs"** tab
2. Look for these success messages:
```
✅ Application started. Press Ctrl+C to shut down.
✅ Now listening on: http://0.0.0.0:8080
✅ Applying migration '20240101000000_InitialCreate'
✅ Applied migration '20240101000000_InitialCreate'
```

### Test the Health Endpoint
```bash
curl https://YOUR-RAILWAY-SERVICE.railway.app/health
```

**Expected Response:**
```json
{
  "status": "Healthy",
  "timestamp": "2024-01-01T12:00:00Z"
}
```

## 🛠️ Troubleshooting Common Issues

### Issue 1: "No PostgreSQL Service Found"
**Solution**: Add PostgreSQL service (Step 2 above)

### Issue 2: "DATABASE_URL Variable Missing"  
**Solution**: 
1. API Service → Settings → Variables → + Variable Reference
2. Select PostgreSQL service → DATABASE_URL

### Issue 3: "Services Not Connected"
**Solution**:
1. Check both services are in the same Railway project
2. Try removing and re-adding the DATABASE_URL reference
3. Or manually copy DATABASE_URL from PostgreSQL to API service

### Issue 4: "Database Connection Still Fails"
**Solution**:
1. Verify PostgreSQL service status is "Active" (green)
2. Check DATABASE_URL format: `postgresql://user:pass@host:port/db`
3. Restart PostgreSQL service if needed

## 🎯 Quick Database URL Format Check

### Railway PostgreSQL URL Format:
```
postgresql://postgres:PASSWORD@HOST.railway.internal:5432/railway
```

### Parts Breakdown:
- **Protocol**: `postgresql://`
- **Username**: `postgres` 
- **Password**: Long generated string
- **Host**: `something.railway.internal`
- **Port**: `5432`
- **Database**: `railway`

## ✅ Success Checklist

When everything is working correctly:

### Railway Dashboard:
- [ ] PostgreSQL service shows "Active" status
- [ ] API service shows "Success" deployment
- [ ] DATABASE_URL variable exists in API service

### Application Logs:
- [ ] "Application started" message appears
- [ ] No database connection errors
- [ ] Database migrations run successfully

### Health Check:
- [ ] `/health` endpoint returns 200 OK
- [ ] Response includes database connectivity status

## 🚀 Next Steps After Database Connection

Once your database is connected and working:

1. **Test API Endpoints**: Try `/swagger` for API documentation
2. **Test User Registration**: POST to `/api/auth/register`
3. **Configure Vercel Frontend**: Update API_BASE_URL
4. **Set up Custom Domains**: Configure DNS for production

---

**🎉 Database Connected Successfully!**

Your Railway PostgreSQL database should now be properly connected to your API service, and your application should start without database connection errors.
